# ADR-0004: SQLite, JSON and Backup Strategy

## Status

Accepted for initial implementation.

## Context

SASD-Training-Control needs to manage many related objects: courses, providers, skills, projects, job applications, links, notes, certificates, tasks, tags and attachments. These objects need filtering, reporting and many-to-many relationships.

At the same time, the application needs JSON for settings, import/export, sample data and backup manifests.

## Decision

Use:

- **SQLite** as the primary application database.
- **JSON** for settings, UI state, import/export and backup manifests.
- **File system** for attachments and generated exports.
- **ZIP archives** for full backups.

## Storage allocation

| Data | Storage |
| --- | --- |
| Courses | SQLite |
| Providers | SQLite |
| Skills | SQLite |
| Projects | SQLite |
| Job applications | SQLite |
| Learning links | SQLite |
| Notes | SQLite |
| Certificate metadata | SQLite |
| Certificate files | File system |
| Course material attachments | File system |
| Tasks | SQLite |
| Tags/categories | SQLite |
| App settings | JSON |
| UI state | JSON |
| Export profiles | JSON |
| Import/export data | JSON/Markdown/CSV |
| Backup manifest | JSON inside ZIP |
| Full backup | ZIP |

## JSON envelope

All structured export and backup manifest JSON files should include a metadata envelope:

```json
{
  "schemaVersion": 1,
  "product": "SASD-Training-Control",
  "createdAtUtc": "2026-07-03T12:00:00Z",
  "format": "training-control-export",
  "data": {}
}
```

## Backup archive structure

A backup ZIP should contain:

```text
manifest.json
data/training-control.db
config/settings.json
config/ui-state.json
attachments/...
exports/optional-readme.txt
```

`manifest.json` should include:

```json
{
  "schemaVersion": 1,
  "product": "SASD-Training-Control",
  "createdAtUtc": "2026-07-03T12:00:00Z",
  "databaseFile": "data/training-control.db",
  "attachmentCount": 0,
  "fileCount": 0,
  "applicationVersion": "0.1.0"
}
```

## Restore strategy

Restore must be conservative:

1. Validate ZIP structure.
2. Validate manifest product name and schema version.
3. Create a pre-restore backup of the current state.
4. Restore into a temporary directory first.
5. Validate the restored database can be opened.
6. Replace current data only after validation.
7. Log only metadata, not private data.

## Import strategy

Imports are not the same as full restore. Imports should merge selected courses, providers, links or notes into the current database.

Import behavior must handle:

- duplicate URLs,
- duplicate provider names,
- unknown skills,
- unknown projects,
- missing attachments,
- schemaVersion mismatch,
- dry-run preview before write.

## Export strategy

Exports shall support:

| Format | Use |
| --- | --- |
| Markdown | Human-readable qualification reports, course summaries, application preparation. |
| CSV | Spreadsheet review and simple external processing. |
| JSON | Re-import, data exchange and backups. |
| PDF | Later printable reports; not required in MVP. |

## Acceptance criteria

- Main data is not stored in scattered JSON files.
- Settings JSON does not duplicate the SQLite database.
- Full backup includes DB, config, attachments and manifest.
- Restore creates a safety backup first.
- Export allows review before sharing.
- Import supports dry-run before writing changes.
