#!/usr/bin/env bash
# Copies the factory into the folder of another product.
# Usage: bash install/install.sh <product folder>
set -euo pipefail

product="${1:?Usage: bash install/install.sh <product folder>}"
install_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
factory="$(dirname "$install_dir")"

if [ ! -e "$product/.git" ]; then
    echo "$product is not a Git repository. Run 'git init' there first." >&2
    exit 1
fi

existing=()
for part in .opencode .github factory opencode.json; do
    if [ -e "$product/$part" ]; then
        existing+=("$part")
    fi
done
if [ "${#existing[@]}" -gt 0 ]; then
    echo "$product already has: ${existing[*]}. Nothing was copied." >&2
    exit 1
fi

# Git knows which files belong to the factory, so job folders and build output stay here.
while IFS= read -r file; do
    mkdir -p "$product/$(dirname "$file")"
    cp "$factory/$file" "$product/$file"
done < <(git -C "$factory" ls-files -- .opencode .github factory opencode.json)

for name in AGENTS.md .gitignore .gitattributes .editorconfig; do
    if [ -e "$product/$name" ]; then
        echo "kept    $name"
        continue
    fi
    if [ "$name" = "AGENTS.md" ]; then
        source="$install_dir/AGENTS.template.md"
    else
        source="$factory/$name"
    fi
    cp "$source" "$product/$name"
    echo "created $name"
done

# A product with its own .gitignore still has to ignore the runtime folders.
for ignored in '/factory/jobs/' '/.worktrees/'; do
    if ! grep -qxF "$ignored" "$product/.gitignore"; then
        echo "$ignored" >> "$product/.gitignore"
    fi
done

echo "The factory is installed in $product."
echo "Next: fill in AGENTS.md, check factory/checks.sh, and commit."
