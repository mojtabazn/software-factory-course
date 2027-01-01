function Invoke-Check([string]$Name, [scriptblock]$Command) {
    & $Command
    if ($LASTEXITCODE -ne 0) {
        Write-Output "FAILED: $Name"
        exit 1
    }
}

Invoke-Check 'restore' { dotnet restore }
Invoke-Check 'build'   { dotnet build --no-restore -warnaserror }
Invoke-Check 'format'  { dotnet format --verify-no-changes }
Invoke-Check 'test'    { dotnet test --no-build }
