# Test Strategy

## Goal

Testing should protect the important decisions and business rules without overengineering the first version.

## Test layers

| Layer | Tests |
| --- | --- |
| Domain | Entity validation, enum rules, status transitions. |
| Application | Use cases, duplicate detection, export filtering, backup workflow decisions. |
| Infrastructure | SQLite repositories, migrations, path service, file storage, JSON settings. |
| UI | Manual smoke tests first; automated UI tests later. |
| Scripts | Build/test scripts and AppData audit. |

## High-priority automated tests

### Path tests

- base path contains `SASD-GmbH`,
- product folder is `SASD-Training-Control`,
- database file name is `training-control.db`,
- directories can be created under temporary test root.

### Domain tests

- course progress cannot be below 0 or above 100,
- completed course may have completed date,
- certificate requires a course,
- task status changes set completed date where appropriate.

### Application tests

- duplicate URLs are detected,
- private notes are excluded from default export,
- application report includes only selected data,
- import dry-run does not write changes.

### Infrastructure tests

- fresh database is created,
- migration version is stored,
- repository can add/read/update course,
- attachment is copied to expected relative path,
- backup ZIP includes manifest.

### Logging tests

- logger writes to the configured log folder,
- private note body is not logged by export/import services,
- errors are logged with metadata only.

## Manual smoke test checklist

1. Start application.
2. Verify dashboard opens.
3. Add provider.
4. Add course.
5. Add skill.
6. Link course to skill.
7. Add link and note.
8. Add certificate metadata.
9. Add learning task.
10. Create Markdown export.
11. Create backup.
12. Restart application and verify data persists.

## Build commands

```powershell
dotnet restore
dotnet build
dotnet test
```

## Acceptance criteria for MVP

- Project builds without errors.
- Domain and application tests pass.
- Path service follows standard.
- Basic CRUD works for courses/providers/skills/links/notes/tasks.
- Backup can be created.
- Markdown or CSV export works.
- README and docs match implemented behavior.
