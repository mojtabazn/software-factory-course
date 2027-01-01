#!/usr/bin/env bash
# The exam: restore, build, format, test. Stops at the first red one.
check() {
    local name="$1"; shift
    if ! "$@"; then
        echo "FAILED: $name"
        exit 1
    fi
}

check restore dotnet restore
check build   dotnet build --no-restore -warnaserror
check format  dotnet format --verify-no-changes
check test    dotnet test --no-build
