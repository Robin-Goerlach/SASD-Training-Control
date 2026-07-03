# File: scripts/build.ps1
# Purpose: Restore and build the SASD-Training-Control solution.
# Date: 2026-07-03

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $repoRoot
try {
    dotnet restore .\SASD-Training-Control.sln
    dotnet build .\SASD-Training-Control.sln --configuration Debug --no-restore
}
finally {
    Pop-Location
}
