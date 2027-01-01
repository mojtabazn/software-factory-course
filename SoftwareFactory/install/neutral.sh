#!/usr/bin/env bash
# Fails when a file of the factory knows the name of a product.
# Usage: bash install/neutral.sh <word> [<word> ...]
set -uo pipefail

if [ "$#" -eq 0 ]; then
    echo "Usage: bash install/neutral.sh <word> [<word> ...]" >&2
    exit 1
fi

install_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
factory="$(dirname "$install_dir")"

grep_args=()
for word in "$@"; do
    grep_args+=(-e "$word")
done

count=0
found=0
while IFS= read -r file; do
    count=$((count + 1))
    while IFS=: read -r line_number line; do
        # Trim leading and trailing whitespace, like the original report.
        trimmed="$(printf '%s' "$line" | sed 's/^[[:space:]]*//; s/[[:space:]]*$//')"
        echo "$factory/$file:$line_number: $trimmed"
        found=1
    done < <(grep -nF "${grep_args[@]}" "$factory/$file" || true)
done < <(git -C "$factory" ls-files -- .opencode .github factory install opencode.json)

if [ "$found" -eq 1 ]; then
    echo "NOT NEUTRAL"
    exit 1
fi
echo "NEUTRAL: $count files checked"
