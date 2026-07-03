# File: scripts/audit_appdata_paths.ps1
# Purpose: Finds inconsistent AppData folder names before they creep into the codebase.
# Date: 2026-07-03

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$patterns = @(
    "%AppData%\\SASD",
    "%AppData%\\SASD-GmbH",
    "Environment.SpecialFolder.ApplicationData",
    "Sasd.SecretManager",
    "SASD\\TaskHostLocal"
)

$violations = @()
foreach ($pattern in $patterns) {
    $matches = Select-String -Path "$repoRoot\*" -Pattern $pattern -Recurse -SimpleMatch -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -notlike "*docs*" -and $_.Path -notlike "*audit_appdata_paths.ps1" }
    $violations += $matches
}

if ($violations.Count -gt 0) {
    Write-Host "Found inconsistent AppData path usage:" -ForegroundColor Red
    $violations | ForEach-Object { Write-Host "$($_.Path):$($_.LineNumber): $($_.Line)" }
    exit 1
}

Write-Host "AppData path audit passed. Standard: %LocalAppData%\SASD-GmbH\SASD-Training-Control" -ForegroundColor Green
