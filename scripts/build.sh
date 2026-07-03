#!/usr/bin/env bash
set -euo pipefail

echo "[INF] Cleaning stale generated files..."
"${SCRIPT_DIR}/cleanup_stale_files.sh"

cd "$(dirname "$0")/.."
./scripts/audit_wpf_namespace_safety.sh
./scripts/audit_appdata_paths.sh
dotnet restore ./SASD-Training-Control.sln
dotnet build ./SASD-Training-Control.sln --configuration Debug --no-restore
