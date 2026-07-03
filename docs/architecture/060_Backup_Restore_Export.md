# Backup, Restore, Export and Import

## Purpose

SASD-Training-Control stores valuable personal and business learning data. The application must make it easy to protect, move and review this data.

## Backup vs export

| Concept | Meaning |
| --- | --- |
| Backup | Full technical copy for restoring the application state. |
| Export | User-readable or exchangeable output, often partial. |
| Import | Bringing external structured data into the current database. |
| Restore | Replacing current application state with a backup state. |

## Backup requirements

A full backup must include:

- SQLite database,
- settings JSON,
- UI state JSON where useful,
- attachment files,
- backup manifest,
- optional readme.

It must not include:

- temporary cache files,
- old logs by default,
- generated exports unless the user explicitly chooses it.

## Backup manifest

```json
{
  "schemaVersion": 1,
  "product": "SASD-Training-Control",
  "applicationVersion": "0.1.0",
  "createdAtUtc": "2026-07-03T12:00:00Z",
  "databasePath": "data/training-control.db",
  "attachmentCount": 0,
  "fileCount": 0,
  "notes": "Manual backup"
}
```

## Restore requirements

Restore must be safe:

1. Show warning.
2. Validate backup archive.
3. Create pre-restore backup of current state.
4. Restore into temporary directory.
5. Validate database can be opened.
6. Replace active data.
7. Log metadata.
8. Show success/failure summary.

## Export profiles

Useful export profiles:

| Profile | Content |
| --- | --- |
| Course list | Course title, provider, status, progress, skills. |
| Skill matrix | Skills, levels, courses, certificates. |
| Application preparation | Target role, required skills, matching courses, gaps. |
| Certificate overview | Completed courses and proof references. |
| Project learning report | Courses and notes linked to a SASD project. |
| Full JSON export | Structured exchange/export data. |

## Markdown export

Markdown is important because it can be copied into GitHub, documents and job-preparation notes.

Example structure:

```markdown
# Training Summary: Linux Engineer

## Relevant skills

- Linux performance: developing
- Bash scripting: strong
- SQLite: beginner

## Completed courses

| Course | Provider | Status | Certificate |
| --- | --- | --- | --- |
| Linux Performance Monitoring | O'Reilly | Completed | Yes |
```

## CSV export

CSV exports should be simple and spreadsheet-friendly. Avoid nested data in early versions.

## JSON export

JSON export should include schema version and product metadata. JSON can be used for backup-like exchange but is not a full restore unless attachments and database are included.

## PDF export

PDF export is useful later for polished reports. It is not required for MVP 0.1.
