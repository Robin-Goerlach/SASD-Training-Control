# SASD-Training-Control

**SASD-Training-Control** manages training courses, learning links, notes, skills, projects, job applications and certificates. It is a lightweight local qualification and learning management tool for SASD, with status tracking, priorities, exports and transparent documentation.

![SASD-Training-Control dashboard mockup](assets/screenshots/dashboard_mock.png)

## Current repository status

This repository contains the initial C#/.NET codebase for the application. It is not just a documentation repository anymore.

Implemented in the first codebase:

- Visual Studio solution for .NET 8
- WPF desktop application shell with explicit namespace-safety rules
- CLI diagnostics tool with standardized console output
- Domain model for courses, providers, skills, notes, links, certificates, projects, job applications and learning tasks
- Application service layer for courses
- SQLite infrastructure with database initializer and course repository
- local SASD-GmbH AppData path standard
- file logger with basic redaction
- ZIP backup service skeleton
- JSON export service skeleton
- sample data seeder
- xUnit test projects
- build, test, AppData-audit and WPF namespace-safety scripts

## Architecture

The solution follows the proven SASD desktop pattern:

```text
src/
  Sasd.TrainingControl.Domain          # Entities, enums, validation, result type
  Sasd.TrainingControl.Application     # Use cases, repository interfaces, DTOs, abstractions
  Sasd.TrainingControl.Infrastructure  # SQLite, paths, logging, backup, export, seed data
  Sasd.TrainingControl.App             # WPF desktop UI, Views, ViewModels, WPF services
  Sasd.TrainingControl.Cli             # CLI diagnostics and maintenance commands

tests/
  Sasd.TrainingControl.Domain.Tests
  Sasd.TrainingControl.Application.Tests
  Sasd.TrainingControl.Infrastructure.Tests
```

## Local data standard

New SASD desktop applications should consistently use:

```text
%LocalAppData%\SASD-GmbH\SASD-Training-Control\
```

Runtime layout:

```text
data\training-control.db
config\
attachments\certificates\
attachments\course-material\
exports\json\
exports\markdown\
backups\manual\
logs\
cache\
```

## Build

From the repository root:

```powershell
dotnet restore .\SASD-Training-Control.sln
dotnet build .\SASD-Training-Control.sln
dotnet test .\SASD-Training-Control.sln
```

Or use the scripts:

```powershell
.\scripts\build.ps1
.\scripts\test.ps1
.\scripts\audit_appdata_paths.ps1
.\scripts\audit_wpf_namespace_safety.ps1
```

On Linux/macOS the non-WPF projects and tests can be inspected, but the WPF app targets Windows:

```bash
./scripts/build.sh
./scripts/test.sh
./scripts/audit_appdata_paths.sh
./scripts/audit_wpf_namespace_safety.sh
```

## CLI

```powershell
dotnet run --project .\src\Sasd.TrainingControl.Cli -- status
dotnet run --project .\src\Sasd.TrainingControl.Cli -- add-course "Linux Performance Monitoring"
```

Console output follows the SASD standard:

```text
[2026-07-03T12:34:56.0000000Z] [INF] [TrainingControlCli] Database: ...
```

## Source reuse

The codebase was designed from patterns already used or planned in SASD repositories such as SASD-Prompt-Manager, SASD-Scientific-Language-Learning, SASD-Workbench, SASD-TaskHost-Local, SASD-Freelancer-LaunchPad, SASD-Health-Research-Notebook, SASD-Feed-Reader and LinkLedger.

The current repository intentionally rebuilds the required pieces in a clean, product-specific way instead of copying files blindly. See:

- `docs/architecture/070_Source_Repository_Reuse_Review.md`
- `docs/architecture/080_WPF_Namespace_Safety.md`

## Next implementation steps

1. Course editor dialog
2. Provider management
3. Skill management and course-skill relations
4. Link and note management
5. Certificate attachment workflow
6. Project/application relation screens
7. Markdown/CSV/JSON reports
8. restore workflow for backups
9. SQLite migration runner
10. UI polish matching the dashboard mockup

## License

The license is intentionally not finalized in this package. See `LICENSE_DECISION.md` before publishing.
