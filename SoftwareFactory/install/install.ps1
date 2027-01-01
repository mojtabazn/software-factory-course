# Copies the factory into the folder of another product.
# Usage: pwsh install/install.ps1 <product folder>
param([Parameter(Mandatory)][string]$Product)
$ErrorActionPreference = 'Stop'

$factory = Split-Path $PSScriptRoot
if (-not (Test-Path "$Product/.git")) { throw "$Product is not a Git repository. Run 'git init' there first." }

$parts = '.claude', '.github', 'factory'
$existing = $parts | Where-Object { Test-Path "$Product/$_" }
if ($existing) { throw "$Product already has: $($existing -join ', '). Nothing was copied." }

# Git knows which files belong to the factory, so job folders and build output stay here.
foreach ($file in git -C $factory ls-files -- $parts) {
    $target = Join-Path $Product $file
    New-Item -ItemType Directory -Force (Split-Path $target) | Out-Null
    Copy-Item (Join-Path $factory $file) $target
}

foreach ($name in 'CLAUDE.md', '.gitignore', '.gitattributes', '.editorconfig') {
    if (Test-Path "$Product/$name") { Write-Output "kept    $name"; continue }
    $source = if ($name -eq 'CLAUDE.md') { "$PSScriptRoot/CLAUDE.template.md" } else { "$factory/$name" }
    Copy-Item $source "$Product/$name"
    Write-Output "created $name"
}

# A product with its own .gitignore still has to ignore the runtime folders.
$ignored = Get-Content "$Product/.gitignore"
'/factory/jobs/', '/.worktrees/' | Where-Object { $_ -notin $ignored } | Add-Content "$Product/.gitignore"

Write-Output "The factory is installed in $Product."
Write-Output "Next: fill in CLAUDE.md, check factory/checks.ps1, and commit."
