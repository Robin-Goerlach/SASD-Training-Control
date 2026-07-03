#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet restore ./SASD-Training-Control.sln
dotnet build ./SASD-Training-Control.sln --configuration Debug --no-restore
