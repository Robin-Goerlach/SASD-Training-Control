# File: scripts/test.ps1
# Purpose: Run all tests.
# Date: 2026-07-03

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $repoRoot
try {
    dotnet test .\SASD-Training-Control.sln --configuration Debug
}
finally {
    Pop-Location
}
