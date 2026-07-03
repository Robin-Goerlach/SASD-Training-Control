# File: scripts/audit_appdata_paths.ps1
# Purpose: Finds inconsistent AppData folder names before they creep into the codebase.
# Date: 2026-07-03

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$patterns = @(
    "%AppData%\SASD",
    "%AppData%\SASD-GmbH",
    "Environment.SpecialFolder.ApplicationData",
    "Sasd.SecretManager",
    "SASD\TaskHostLocal"
)

$searchRoots = @(
    Join-Path $repoRoot "src",
    Join-Path $repoRoot "tests",
    Join-Path $repoRoot "scripts"
) | Where-Object { Test-Path $_ }

$excludedFiles = @(
    "audit_appdata_paths.ps1",
    "audit_appdata_paths.sh",
    "audit_wpf_namespace_safety.ps1",
    "audit_wpf_namespace_safety.sh"
)

$violations = New-Object System.Collections.Generic.List[object]
foreach ($root in $searchRoots) {
    $files = Get-ChildItem -Path $root -File -Recurse | Where-Object { $excludedFiles -notcontains $_.Name }
    foreach ($pattern in $patterns) {
        $matches = Select-String -Path $files.FullName -Pattern $pattern -SimpleMatch -ErrorAction SilentlyContinue
        foreach ($match in $matches) {
            $violations.Add($match) | Out-Null
        }
    }
}

if ($violations.Count -gt 0) {
    Write-Host "Found inconsistent AppData path usage:" -ForegroundColor Red
    foreach ($violation in $violations) {
        Write-Host "$($violation.Path):$($violation.LineNumber): $($violation.Line)" -ForegroundColor Red
    }
    exit 1
}

Write-Host "AppData path audit passed. Standard: %LocalAppData%\SASD-GmbH\SASD-Training-Control" -ForegroundColor Green
