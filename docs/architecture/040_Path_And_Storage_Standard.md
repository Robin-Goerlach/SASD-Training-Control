# Path and Storage Standard

This document repeats and operationalizes ADR-0002.

## Standard base path

```text
%LocalAppData%\SASD-GmbH\SASD-Training-Control\
```

## Folder responsibilities

| Folder | Responsibility |
| --- | --- |
| `data/` | SQLite database and future DB-related files. |
| `config/` | Settings JSON, UI state JSON and export profiles. |
| `attachments/` | User-added files such as certificates and course material. |
| `exports/` | User-created exports in Markdown, CSV, JSON or PDF. |
| `backups/` | Full backup ZIP archives. |
| `logs/` | Technical log files. |
| `cache/` | Disposable temporary/cache files. |

## Attachment layout

```text
attachments/
  certificates/
  course-material/
  screenshots/
  other/
```

## File naming recommendations

### SQLite

```text
data/training-control.db
```

### Settings

```text
config/settings.json
config/ui-state.json
config/export-profiles.json
```

### Backups

```text
backups/manual/training-control-backup-2026-07-03_1430.zip
backups/automatic/training-control-auto-2026-07-03_0200.zip
```

### Logs

```text
logs/training-control-2026-07-03.log
```

### Exports

```text
exports/markdown/training-summary-2026-07-03.md
exports/csv/courses-2026-07-03.csv
exports/json/training-control-export-2026-07-03.json
exports/pdf/qualification-report-2026-07-03.pdf
```

## Path service responsibilities

The path service must:

- compute the base directory,
- create required directories on first startup,
- expose well-known subdirectories,
- avoid hardcoded user profile paths,
- support test override paths,
- provide a safe display version for settings/about screens.

## Test requirements

Automated tests should verify:

- company folder is `SASD-GmbH`,
- product folder is `SASD-Training-Control`,
- database file name is `training-control.db`,
- no code accidentally contains `%AppData%\SASD\`,
- path service can create directories under a temporary root.
