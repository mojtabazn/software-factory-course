#!/usr/bin/env bash
# Turns one requirement document into one GitHub issue.
# Usage: bash factory/send.sh <file.md> [--start]
#   --start also adds the label, so the factory may begin.
set -euo pipefail

file=""
start=0
for arg in "$@"; do
    case "$arg" in
        --start) start=1 ;;
        *) file="$arg" ;;
    esac
done
if [ -z "$file" ]; then
    echo "Usage: bash factory/send.sh <file.md> [--start]" >&2
    exit 1
fi

title="$(head -n 1 "$file" | sed 's/^#[[:space:]]*//')"
label="$(python3 -c 'import json; print(json.load(open("factory/config.json"))["labels"]["queue"])')"

options=()
if [ "$start" -eq 1 ]; then
    options=(--label "$label")
fi

gh issue create --title "$title" --body-file "$file" "${options[@]}"
