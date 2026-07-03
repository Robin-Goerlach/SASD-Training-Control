# Release Plan Version 1

## Version 0.1 - Repository and architecture baseline

Goals:

- repository structure,
- documentation baseline,
- ADRs,
- source skeleton,
- path service,
- logger interfaces,
- SQLite schema draft,
- first tests.

Suggested issues:

1. Create .NET 8 solution.
2. Add domain project.
3. Add application project.
4. Add infrastructure project.
5. Add WPF app project.
6. Implement path service.
7. Add AppData path tests.
8. Implement basic logger.
9. Add SQLite connection factory.
10. Add first migration.

## Version 0.2 - Course/provider/skill MVP

Goals:

- manage providers,
- manage courses,
- manage skills,
- link courses and skills,
- search/filter course list,
- persist data in SQLite.

## Version 0.3 - Links, notes and tasks

Goals:

- add learning links,
- duplicate URL detection,
- add notes with visibility,
- add learning tasks,
- dashboard counts.

## Version 0.4 - Projects and applications

Goals:

- manage SASD projects,
- manage job applications,
- link courses to projects/applications,
- show skill gaps.

## Version 0.5 - Certificates and attachments

Goals:

- certificate metadata,
- attachment storage,
- certificate overview,
- expiration date support.

## Version 0.6 - Export and reporting

Goals:

- Markdown export,
- CSV export,
- JSON export,
- application preparation report,
- skill matrix.

## Version 0.7 - Backup and restore

Goals:

- manual ZIP backup,
- manifest,
- restore validation,
- pre-restore backup.

## Version 0.8 - UI polish and dashboard

Goals:

- dashboard cards,
- better filters,
- quick add actions,
- settings page,
- backup status.

## Version 0.9 - Quality pass

Goals:

- test coverage improvement,
- documentation update,
- manual smoke test,
- export privacy review,
- AppData audit.

## Version 1.0 - First stable release

Goals:

- reliable local training management,
- documented install/start workflow,
- stable data model,
- backup/restore tested,
- usable exports,
- consistent SASD standards.
