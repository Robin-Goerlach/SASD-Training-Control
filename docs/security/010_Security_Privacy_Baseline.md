# Security and Privacy Baseline

## Security goal

SASD-Training-Control stores personal learning notes, job-application context, certificates and local files. The application must behave carefully even though it is a local single-user tool.

## Principles

1. Local-first by default.
2. No telemetry in version 1.
3. No silent upload.
4. No cloud dependency.
5. No secrets in the repository.
6. No private notes in logs.
7. Backups before destructive operations.
8. Export preview before sharing.
9. Clear separation between private/internal/exportable notes.
10. Future encryption can be added, but is not required for MVP.

## Data classification

| Data | Sensitivity | Handling |
| --- | --- | --- |
| Course title/provider | Low to medium | Normal storage. |
| Course notes | Medium to high | Do not log; export only by choice. |
| Job application notes | High | Private by default. |
| Certificates | High | Store locally; do not log content. |
| Attachments | Medium to high | File system with metadata in DB. |
| Links | Low to medium | Watch for private query parameters. |
| Logs | Medium | Redacted, local only. |

## Export rules

- Private notes are excluded by default.
- The UI must show whether private/internal/exportable notes are included.
- Certificate file attachments are not included in normal reports unless explicitly selected.
- JSON export should be marked as potentially sensitive.

## Logging rules

Do not log:

- full notes,
- certificate contents,
- full application details,
- full local personal paths,
- secrets,
- full exported documents.

## Backup rules

- Backups are sensitive because they may contain everything.
- Backup ZIP files should be stored locally by default.
- User is responsible for external storage security.
- Restore should create a pre-restore backup.

## Future enhancements

- Optional database encryption.
- Optional attachment encryption.
- Password-protected export packages.
- Sensitive-note detection before export.
- Separate private/business profiles.
