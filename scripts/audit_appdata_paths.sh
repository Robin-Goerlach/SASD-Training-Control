#!/usr/bin/env bash
# File: scripts/audit_appdata_paths.sh
# Purpose: Finds inconsistent AppData folder names before they creep into the codebase.
# Date: 2026-07-03

set -euo pipefail
cd "$(dirname "$0")/.."
violations=0
patterns=(
  "%AppData%\\SASD"
  "%AppData%\\SASD-GmbH"
  "Environment.SpecialFolder.ApplicationData"
  "Sasd.SecretManager"
  "SASD\\TaskHostLocal"
)

for pattern in "${patterns[@]}"; do
  if grep -R --line-number --fixed-strings "$pattern" src tests scripts \
    --exclude='audit_appdata_paths.sh' \
    --exclude='audit_appdata_paths.ps1' \
    --exclude='audit_wpf_namespace_safety.sh' \
    --exclude='audit_wpf_namespace_safety.ps1' >/tmp/stc_appdata_audit.txt 2>/dev/null; then
    cat /tmp/stc_appdata_audit.txt
    violations=1
  fi
done

if [ "$violations" -ne 0 ]; then
  echo "Found inconsistent AppData path usage" >&2
  exit 1
fi

echo "AppData path audit passed. Standard: %LocalAppData%\\SASD-GmbH\\SASD-Training-Control"
