#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet test ./SASD-Training-Control.sln --configuration Debug
