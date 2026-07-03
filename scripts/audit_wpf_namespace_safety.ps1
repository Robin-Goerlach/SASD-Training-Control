# File: scripts/audit_wpf_namespace_safety.ps1
# Purpose: Detect common WPF namespace/type conflicts before build failures occur.
# Date: 2026-07-03

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$appRoot = Join-Path $repoRoot "src\Sasd.TrainingControl.App"

$problems = New-Object System.Collections.Generic.List[string]

function Add-Problem([string]$message) {
    $script:problems.Add($message) | Out-Null
}

$csFiles = Get-ChildItem -Path $appRoot -Filter *.cs -Recurse

foreach ($file in $csFiles) {
    $content = Get-Content -Path $file.FullName -Raw
    $relative = Resolve-Path -Path $file.FullName -Relative

    if ($content -match 'public\s+partial\s+class\s+App\s*:\s*Application\b') {
        Add-Problem "$relative inherits from Application without System.Windows.Application alias."
    }

    if ($content -match '^using\s+Sasd\.TrainingControl\.Application\s*;' -or $content -match '^using\s+Sasd\.TrainingControl\.Application\s*=') {
        Add-Problem "$relative imports the Application layer root namespace. Use specific namespaces such as Application.Courses."
    }

    if ($content -match 'namespace\s+Sasd\.TrainingControl\.App;\s*public\s+partial\s+class\s+MainWindow') {
        Add-Problem "$relative keeps MainWindow in the root App namespace. Use Sasd.TrainingControl.App.Views."
    }
}

$appXaml = Join-Path $appRoot "App.xaml"
if (Test-Path $appXaml) {
    $content = Get-Content -Path $appXaml -Raw
    if ($content -notmatch 'x:Class="Sasd\.TrainingControl\.App\.App"') {
        Add-Problem "App.xaml x:Class does not match Sasd.TrainingControl.App.App."
    }
}

$mainWindowXaml = Join-Path $appRoot "Views\MainWindow.xaml"
if (Test-Path $mainWindowXaml) {
    $content = Get-Content -Path $mainWindowXaml -Raw
    if ($content -notmatch 'x:Class="Sasd\.TrainingControl\.App\.Views\.MainWindow"') {
        Add-Problem "Views/MainWindow.xaml x:Class does not match Sasd.TrainingControl.App.Views.MainWindow."
    }
} else {
    Add-Problem "Views/MainWindow.xaml is missing."
}

if ($problems.Count -gt 0) {
    Write-Host "WPF namespace safety audit failed:" -ForegroundColor Red
    foreach ($problem in $problems) {
        Write-Host " - $problem" -ForegroundColor Red
    }
    exit 1
}

Write-Host "WPF namespace safety audit passed." -ForegroundColor Green
