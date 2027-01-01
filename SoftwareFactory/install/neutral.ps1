# Fails when a file of the factory knows the name of a product.
# Usage: pwsh install/neutral.ps1 <word> [<word> ...]
param([Parameter(Mandatory, ValueFromRemainingArguments)][string[]]$Words)

$factory = Split-Path $PSScriptRoot
$files = git -C $factory ls-files -- .claude .github factory install | ForEach-Object { Join-Path $factory $_ }
$found = Select-String -Path $files -Pattern $Words -SimpleMatch

$found | ForEach-Object { Write-Output "$($_.Path):$($_.LineNumber): $($_.Line.Trim())" }
Write-Output $(if ($found) { 'NOT NEUTRAL' } else { "NEUTRAL: $($files.Count) files checked" })
exit ($found ? 1 : 0)
