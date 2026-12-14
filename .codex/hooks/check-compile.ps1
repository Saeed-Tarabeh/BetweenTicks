. "$PSScriptRoot/hook-common.ps1"

try {
    $data = Read-HookInput
    if (-not (Test-EditTarget $data 'cs')) { exit 0 }
    Wait-UnityCompilation
} catch {
    @{ decision = 'block'; reason = $_.Exception.Message } | ConvertTo-Json -Compress
}
