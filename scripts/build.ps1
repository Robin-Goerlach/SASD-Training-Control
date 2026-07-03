# File: scripts/build.ps1
# Purpose: Restore, audit and build the SASD-Training-Control solution.
# Date: 2026-07-03

$ErrorActionPreference = "Stop"

Write-Host "[INF] Cleaning stale generated files..."
& "$PSScriptRoot\cleanup_stale_files.ps1"

$repoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $repoRoot
try {
    .\scripts\audit_wpf_namespace_safety.ps1
    .\scripts\audit_appdata_paths.ps1
    dotnet restore .\SASD-Training-Control.sln
    dotnet build .\SASD-Training-Control.sln --configuration Debug --no-restore
}
finally {
    Pop-Location
}
