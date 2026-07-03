#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
violations=0
for pattern in "%AppData%\\SASD" "%AppData%\\SASD-GmbH" "Environment.SpecialFolder.ApplicationData" "Sasd.SecretManager" "SASD\\TaskHostLocal"; do
  if grep -R --line-number --fixed-strings "$pattern" src tests scripts --exclude='audit_appdata_paths.sh' >/tmp/stc_appdata_audit.txt 2>/dev/null; then
    cat /tmp/stc_appdata_audit.txt
    violations=1
  fi
done
if [ "$violations" -ne 0 ]; then
  echo "Found inconsistent AppData path usage" >&2
  exit 1
fi
echo "AppData path audit passed. Standard: %LocalAppData%\\SASD-GmbH\\SASD-Training-Control"
