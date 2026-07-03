#!/usr/bin/env bash
# Path: scripts/cleanup_stale_files.sh
# Purpose: Remove obsolete files that may remain when a new generated repository package is extracted over an older one.
# Date: 2026-07-03

set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "${SCRIPT_DIR}/.." && pwd)"

STALE_FILES=(
  "tests/Sasd.TrainingControl.Application.Tests/AppPathServiceTests.cs"
)

removed=0

for relative_path in "${STALE_FILES[@]}"; do
  full_path="${REPO_ROOT}/${relative_path}"

  if [[ -f "${full_path}" ]]; then
    rm -f "${full_path}"
    echo "[INF] Removed stale file: ${relative_path}"
    removed=$((removed + 1))
  else
    echo "[INF] Stale file not present: ${relative_path}"
  fi
done

echo "[INF] Cleanup completed. Removed files: ${removed}"
