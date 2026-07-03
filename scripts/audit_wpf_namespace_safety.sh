#!/usr/bin/env bash
# File: scripts/audit_wpf_namespace_safety.sh
# Purpose: Detect common WPF namespace/type conflicts before build failures occur.
# Date: 2026-07-03

set -euo pipefail
cd "$(dirname "$0")/.."
app_root="src/Sasd.TrainingControl.App"
problems=()

while IFS= read -r -d '' file; do
  if grep -Eq 'public[[:space:]]+partial[[:space:]]+class[[:space:]]+App[[:space:]]*:[[:space:]]*Application\b' "$file"; then
    problems+=("$file inherits from Application without System.Windows.Application alias.")
  fi

  if grep -Eq '^using[[:space:]]+Sasd\.TrainingControl\.Application[[:space:]]*;' "$file"; then
    problems+=("$file imports the Application layer root namespace. Use specific namespaces such as Application.Courses.")
  fi

  if grep -Eq 'namespace[[:space:]]+Sasd\.TrainingControl\.App;.*public[[:space:]]+partial[[:space:]]+class[[:space:]]+MainWindow' "$file"; then
    problems+=("$file keeps MainWindow in the root App namespace. Use Sasd.TrainingControl.App.Views.")
  fi
done < <(find "$app_root" -name '*.cs' -print0)

if ! grep -Eq 'x:Class="Sasd\.TrainingControl\.App\.App"' "$app_root/App.xaml"; then
  problems+=("App.xaml x:Class does not match Sasd.TrainingControl.App.App.")
fi

if [[ ! -f "$app_root/Views/MainWindow.xaml" ]]; then
  problems+=("Views/MainWindow.xaml is missing.")
elif ! grep -Eq 'x:Class="Sasd\.TrainingControl\.App\.Views\.MainWindow"' "$app_root/Views/MainWindow.xaml"; then
  problems+=("Views/MainWindow.xaml x:Class does not match Sasd.TrainingControl.App.Views.MainWindow.")
fi

if (( ${#problems[@]} > 0 )); then
  echo "WPF namespace safety audit failed:" >&2
  printf ' - %s\n' "${problems[@]}" >&2
  exit 1
fi

echo "WPF namespace safety audit passed."
