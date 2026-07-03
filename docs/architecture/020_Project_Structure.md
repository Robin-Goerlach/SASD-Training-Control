# Project Structure

## Root layout

```text
SASD-Training-Control/
  README.md
  CHANGELOG.md
  LICENSE_DECISION.md
  .gitignore
  global.json
  Directory.Build.props
  SASD-Training-Control.sln

  assets/
    screenshots/
      dashboard_mock.png

  docs/
    requirements/
    adr/
    architecture/
    database/
    product/
    security/
    testing/
    operations/
    roadmap/
    traceability/

  scripts/
    build.ps1
    build.sh
    test.ps1
    test.sh
    audit_appdata_paths.ps1
    audit_appdata_paths.sh

  samples/
    import/
      courses.sample.json

  src/
    Sasd.TrainingControl.App/
    Sasd.TrainingControl.Application/
    Sasd.TrainingControl.Domain/
    Sasd.TrainingControl.Infrastructure/

  tests/
    Sasd.TrainingControl.Domain.Tests/
    Sasd.TrainingControl.Application.Tests/
```

## Source projects

### Sasd.TrainingControl.Domain

Contains domain entities, enums and domain-level rules.

Expected folders:

```text
Entities/
Enums/
ValueObjects/
```

### Sasd.TrainingControl.Application

Contains use cases, service interfaces, DTOs and application-level validation.

Expected folders:

```text
Abstractions/
Courses/
Providers/
Skills/
Applications/
Links/
Notes/
Certificates/
Tasks/
Reports/
Backups/
```

### Sasd.TrainingControl.Infrastructure

Contains persistence, file system, JSON, backup and logging implementations.

Expected folders:

```text
Persistence/
Files/
Json/
Logging/
Paths/
Backups/
```

### Sasd.TrainingControl.App

Contains WPF UI and composition root.

Expected folders:

```text
Views/
ViewModels/
Controls/
Services/
Assets/
```

## Tests

Test projects should avoid WPF dependency where possible.

```text
tests/
  Sasd.TrainingControl.Domain.Tests/
  Sasd.TrainingControl.Application.Tests/
  Sasd.TrainingControl.Infrastructure.Tests/   # planned when persistence is implemented
```

## Naming rules

- Namespace root: `Sasd.TrainingControl`.
- Product display name: `SASD-Training-Control`.
- Company folder: `SASD-GmbH`.
- SQLite file: `training-control.db`.
- Main solution file: `SASD-Training-Control.sln`.

## File header recommendation

C# source files should start with a short purpose-oriented header:

```csharp
// File: Domain/Entities/Course.cs
// Purpose: Represents a managed training course in SASD-Training-Control.
// Date: 2026-07-03
```

This is not meant to replace Git history. It helps while the project is still small and educational.

## Documentation rule

Every relevant design decision should go into either:

- an ADR for durable decisions,
- an architecture document for structure,
- a product document for behavior,
- a test document for verification,
- or the changelog for release history.

Do not hide important design choices only in chat conversations.
