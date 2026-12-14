$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

function Read-HookInput {
    [Console]::InputEncoding = [Text.Encoding]::UTF8
    [Console]::In.ReadToEnd() | ConvertFrom-Json
}

function Test-EditTarget($InputData, [string]$Extension) {
    $inputValue = $InputData.tool_input
    $patch = if ($inputValue -is [string]) { $inputValue } elseif ($inputValue.patch) {
        $inputValue.patch
    } else { $inputValue.input }
    $header = '(?im)^\*\*\* (?:Add File:|Update File:|Delete File:|Move to:) .+\.(?:' + $Extension + ')[ \t]*\r?$'
    $fileWrite = $InputData.tool_name -in @('apply_patch', 'write_file', 'edit_file', 'Write', 'Edit', 'MultiEdit')
    if ($patch -match $header -or ($fileWrite -and $inputValue.file_path -match ('\.(?:' + $Extension + ')$'))) {
        return $true
    }

    # Recognize literal targets in common PowerShell writes and redirects.
    $command = if ($inputValue.command) { $inputValue.command } else { $inputValue.cmd }
    $writeTarget = '(?i)(?:\b(?:Set-Content|Add-Content|Out-File|Clear-Content|Remove-Item|sc|ac|ri|del|rm)\s+(?:-(?:LiteralPath|FilePath|Path)\s+)?|\[(?:System\.)?IO\.File\]::(?:Write|Append)\w+\(\s*|(?<![<>=])>{1,2}\s*)(?:"[^"\r\n]*|''[^''\r\n]*|[^ \t\r\n;|(),''"]+)\.(?:' + $Extension + ')(?=["''\s;|),]|$)'
    return ($command -match $writeTarget)
}

function Invoke-UnityCli([string]$Arguments, [int]$TimeoutSeconds, [Diagnostics.Stopwatch]$PollTimer) {
    $cli = Join-Path $env:LOCALAPPDATA 'Unity\bin\unity.exe'
    if (-not (Test-Path -LiteralPath $cli -PathType Leaf)) {
        throw "Unity CLI unavailable at $cli."
    }
    $root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
    $info = New-Object Diagnostics.ProcessStartInfo
    $info.FileName = $cli
    $info.WorkingDirectory = $root
    $info.Arguments = 'command --project-path "' + $root + '" ' + $Arguments + ' --format json'
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $info.StandardOutputEncoding = [Text.Encoding]::UTF8
    $info.StandardErrorEncoding = [Text.Encoding]::UTF8

    $timer = [Diagnostics.Stopwatch]::StartNew()
    $limit = $TimeoutSeconds * 1000
    $process = [Diagnostics.Process]::Start($info)
    try {
        $stdout = $process.StandardOutput.ReadToEndAsync()
        $stderr = $process.StandardError.ReadToEndAsync()
        $remaining = $limit - $timer.ElapsedMilliseconds
        if ($PollTimer) { $remaining = [Math]::Min($remaining, 50000 - $PollTimer.ElapsedMilliseconds) }
        if (-not $process.WaitForExit([Math]::Max(0, $remaining))) {
            try { $process.Kill() } catch [InvalidOperationException] {}
            throw "Unity CLI timed out: $Arguments."
        }
        $remaining = $limit - $timer.ElapsedMilliseconds
        if ($PollTimer) { $remaining = [Math]::Min($remaining, 50000 - $PollTimer.ElapsedMilliseconds) }
        if (-not [Threading.Tasks.Task]::WaitAll([Threading.Tasks.Task[]]@($stdout, $stderr), [Math]::Max(0, $remaining))) {
            throw "Unity CLI output did not close: $Arguments."
        }
        try {
            $response = ConvertFrom-Json -InputObject $stdout.Result
            if ($response.success -isnot [bool]) { throw 'Missing CLI success flag.' }
        } catch {
            $details = @($stderr.Result.Trim(), $stdout.Result.Trim()) -ne ''
            throw "Invalid Unity CLI response for $Arguments (exit $($process.ExitCode)): $($_.Exception.Message) $($details -join ' ')"
        }
        $messages = @($response.errors | ForEach-Object { $_.message } | Where-Object { $_ })
        if ($stderr.Result.Trim()) { $messages += $stderr.Result.Trim() }
        [pscustomobject]@{
            Code = $process.ExitCode
            Success = $process.ExitCode -eq 0 -and $response.success
            Result = $response.data.result
            ErrorText = $messages -join [Environment]::NewLine
        }
    } finally {
        $process.Dispose()
    }
}

function Wait-UnityCompilation {
    $acknowledged = $false
    for ($attempt = 1; $attempt -le 3; $attempt++) {
        try {
            $request = Invoke-UnityCli 'script recompile' 5
            $acknowledged = $request.Success -and $request.Result.status -in @('compiling', 'up_to_date')
            if ($acknowledged -or $request.Result.status -eq 'failed') {
                break
            }
            $lastError = "Recompile request exited $($request.Code). $($request.ErrorText)"
        } catch {
            $lastError = $_.Exception.Message
        }
        if ($attempt -lt 3) { Start-Sleep -Seconds 1 }
    }

    $timer = [Diagnostics.Stopwatch]::StartNew()
    $wasReady = $false
    while ($timer.Elapsed.TotalSeconds -lt 50) {
        $status = $editor = $null
        try {
            $poll = Invoke-UnityCli 'script recompile_status' 4 $timer
            if (-not $poll.Success) { throw "Compile status exited $($poll.Code). $($poll.ErrorText)" }
            $status = $poll.Result
            if ($status.status -notin @('idle', 'triggered', 'compiling', 'completed', 'up_to_date')) {
                throw 'Unexpected Unity compilation status.'
            }
            if ($acknowledged -and $status.status -in @('completed', 'up_to_date') -and
                -not $status.failed -and $timer.ElapsedMilliseconds -lt 50000) {
                $ready = Invoke-UnityCli 'editor status' 4 $timer
                if (-not $ready.Success) { throw "Editor status exited $($ready.Code). $($ready.ErrorText)" }
                $editor = $ready.Result
            }
        } catch {
            $lastPollError = $_.Exception.Message
        }

        if ($status.failed -eq $true -or ($status.status -eq 'up_to_date' -and $status.compilationFailed -eq $true)) {
            $errors = $status.errors -join [Environment]::NewLine
            if (-not $errors -and $timer.ElapsedMilliseconds -lt 50000) {
                try {
                    $console = Invoke-UnityCli 'console get --level error --tail 100' 4 $timer
                    if (-not $console.Success) { throw "Console query exited $($console.Code). $($console.ErrorText)" }
                    $errors = $console.Result.entries.message |
                        Where-Object { $_ -match '\berror\s+CS\d+\b' } |
                        Select-Object -Unique
                    $errors = $errors -join [Environment]::NewLine
                } catch {
                    $lastPollError = $_.Exception.Message
                }
            }
            if (-not $errors) { throw "Unity reported compilation failure without compiler diagnostics. $lastError $lastPollError" }
            throw "Unity compilation failed:$([Environment]::NewLine)$errors"
        }

        if (-not $acknowledged) { throw "Unity did not acknowledge recompilation. $lastError $lastPollError" }
        # Require readiness on two polls to allow the completion-to-reload transition.
        $isReady = $editor.status -eq 'ready' -and $editor.compiling -eq $false -and
            $editor.domainReloadInProgress -eq $false -and $status.failed -eq $false
        if ($isReady -and $wasReady) { return }
        $wasReady = $isReady
        $remaining = 50000 - $timer.ElapsedMilliseconds
        if ($remaining -gt 0) { Start-Sleep -Milliseconds ([Math]::Min(1000, $remaining)) }
    }
    $detail = if ($lastPollError) { " Last polling error: $lastPollError" } else {
        " Last compilation status: $($status.status). Last Editor status: $($editor.status)."
    }
    throw "Unity compilation or Editor readiness could not be confirmed before the deadline.$detail"
}
