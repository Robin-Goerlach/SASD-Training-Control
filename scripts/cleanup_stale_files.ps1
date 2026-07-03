# Path: scripts/cleanup_stale_files.ps1
# Purpose: Remove obsolete files that may remain when a new generated repository package is extracted over an older one.
# Date: 2026-07-03

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot

$staleFiles = @(
    "tests\Sasd.TrainingControl.Application.Tests\AppPathServiceTests.cs"
)

$removed = 0

foreach ($relativePath in $staleFiles) {
    $fullPath = Join-Path $repoRoot $relativePath

    if (Test-Path $fullPath) {
        Remove-Item $fullPath -Force
        Write-Host "[INF] Removed stale file: $relativePath"
        $removed++
    }
    else {
        Write-Host "[INF] Stale file not present: $relativePath"
    }
}

Write-Host "[INF] Cleanup completed. Removed files: $removed"
