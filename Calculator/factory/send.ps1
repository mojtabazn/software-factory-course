# Turns one requirement document into one GitHub issue.
# Usage: pwsh factory/send.ps1 <file.md> [-Start]
#   -Start also adds the label, so the factory may begin.
param(
    [Parameter(Mandatory)][string]$File,
    [switch]$Start
)

$title = (Get-Content $File -TotalCount 1) -replace '^#\s*', ''
$label = (Get-Content factory/config.json -Raw | ConvertFrom-Json).labels.queue
$options = if ($Start) { '--label', $label } else { @() }

gh issue create --title $title --body-file $File @options
