. "$PSScriptRoot/hook-common.ps1"

$data = Read-HookInput
if (Test-EditTarget $data 'unity|prefab|asset') {
    @{
        decision = 'block'
        reason = 'Direct text edits to .unity, .prefab and .asset files are blocked. Modify Unity assets through the Editor or supported Unity CLI commands.'
    } | ConvertTo-Json -Compress
}
