. "$PSScriptRoot/hook-common.ps1"

try {
    $data = Read-HookInput
    if ($data.stop_hook_active -eq $true) { exit 0 }
    if ($data.stop_hook_active -ne $false) { throw 'Missing Codex Stop loop state.' }

    $root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
    $tracked = git -C $root diff --name-only --no-renames HEAD -- ':(icase,glob)**/*.cs'
    if ($LASTEXITCODE -ne 0) { throw 'Could not compare C# files to HEAD.' }
    $untracked = git -C $root ls-files --others --exclude-standard -- ':(icase,glob)**/*.cs'
    if ($LASTEXITCODE -ne 0) { throw 'Could not check for untracked C# files.' }
    if (-not ($tracked -or $untracked)) { exit 0 }

    Wait-UnityCompilation
    $run = Invoke-UnityCli 'test run --mode editor --timeout 80' 90
    $results = @($run.Result | Where-Object { $null -ne $_ })
    $failed = @($results | Where-Object status -eq 'Failed')
    if ($failed.Count) {
        $details = $failed | ForEach-Object { "$($_.fullName): $($_.message)" }
        $newline = [Environment]::NewLine
        throw ((@('Edit Mode test failures:') + $details + $run.ErrorText) -join $newline).TrimEnd()
    }
    if (-not $run.Success) { throw "Edit Mode test execution failed (exit $($run.Code)). $($run.ErrorText)" }
    if ($results.Count -eq 0) { throw 'No Edit Mode test results were returned.' }
    if ($results | Where-Object { -not $_.fullName -or $_.status -ne 'Passed' }) {
        throw 'At least one Edit Mode result was skipped, inconclusive, or unrecognized.'
    }
} catch {
    @{ decision = 'block'; reason = $_.Exception.Message } | ConvertTo-Json -Compress
}
