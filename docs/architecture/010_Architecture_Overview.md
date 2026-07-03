# Architecture Overview

## Architectural goal

SASD-Training-Control shall be a small but professionally structured local desktop application. It should be easy to understand, test and explain. The goal is not maximum enterprise complexity, but a clean architecture that can grow without becoming a one-file CRUD tool.

## Architectural style

The application is designed as a **modular local monolith** with clear internal boundaries.

```text
+--------------------------------------------------+
| WPF App / Presentation                           |
| MainWindow, Views, ViewModels, UserMessageService|
+-------------------------+------------------------+
                          |
                          v
+--------------------------------------------------+
| Application Layer                                |
| Use cases, services, DTOs, validation, workflows |
+-------------------------+------------------------+
                          |
                          v
+--------------------------------------------------+
| Domain Layer                                     |
| Entities, value objects, enums, business rules   |
+-------------------------+------------------------+
                          |
                          v
+--------------------------------------------------+
| Infrastructure Layer                             |
| SQLite, file system, JSON config, logging        |
+--------------------------------------------------+
```

## Project layers

### App layer

Responsibilities:

- WPF window and navigation.
- ViewModels.
- UI commands.
- User-facing messages.
- Binding to application services.
- UI-only formatting.

Must not contain:

- SQL statements.
- file system path decisions.
- business rules that belong in domain/application.
- backup/restore implementation details.

### Application layer

Responsibilities:

- Use cases such as create course, complete course, attach certificate, export report.
- Coordination between repositories.
- Input validation that spans multiple domain objects.
- DTOs and service results.
- Import/export workflows.

Must not contain:

- WPF code.
- direct SQL.
- direct `MessageBox.Show`.
- absolute file paths.

### Domain layer

Responsibilities:

- Core objects: Course, Provider, Skill, Project, JobApplication, Link, Note, Certificate, Task.
- Enums: CourseStatus, Priority, SkillLevel, Visibility.
- Business rules independent of UI/storage.
- Small value objects where useful.

Must not contain:

- SQLite.
- JSON serializer details.
- WPF.
- logging implementation.

### Infrastructure layer

Responsibilities:

- SQLite repositories.
- database initialization and migrations.
- file attachment storage.
- JSON settings store.
- backup/restore file operations.
- logging implementation.
- path service implementation.

Must not contain:

- UI dialogs.
- business decisions hidden in SQL only.

## Main application modules

| Module | Purpose |
| --- | --- |
| Course Management | Manage training courses and status. |
| Provider Management | Manage providers such as O'Reilly, LinkedIn Learning, Udemy and vendors. |
| Skill Management | Track skills and skill levels. |
| Project Linkage | Connect trainings to SASD projects. |
| Application Linkage | Connect trainings to job applications and skill gaps. |
| Link Management | Manage URLs and research sources. |
| Note Management | Store learning notes and comments. |
| Certificate Management | Store certificate metadata and attachments. |
| Task Management | Track learning tasks and deadlines. |
| Reporting | Markdown/CSV/JSON reports. |
| Backup/Restore | Safe local backups. |
| Settings | Local configuration and path display. |

## Error handling approach

- Domain methods should prevent invalid state where possible.
- Application services should return explicit success/failure results or throw controlled exceptions for unexpected failures.
- UI should show understandable user messages.
- Infrastructure should log technical details without leaking private content.

## Data flow example: Add course

1. User opens Courses view.
2. User enters title, provider, URL, category and initial skills.
3. ViewModel validates required UI fields.
4. Application service validates business rules and duplicate URL/title hints.
5. Repository stores the course and relationship rows.
6. Application service returns result.
7. UI shows success or warning.
8. Technical log records metadata only.

## Data flow example: Attach certificate

1. User selects a completed course.
2. User adds a certificate PDF or screenshot.
3. Application service validates file existence and allowed size/type.
4. Infrastructure copies file into the attachment folder.
5. Repository stores certificate metadata and attachment reference.
6. A backup warning may be shown if no recent backup exists.

## Data flow example: Export application report

1. User opens a job application.
2. User chooses report type: skill gap, completed courses, relevant certificates.
3. Application service collects selected data.
4. Export service renders Markdown or CSV.
5. UI shows preview before writing file.
6. Export is written to the export folder.
7. Log records report type and object counts, not private note bodies.

## Non-goals for version 1

- Multi-user server application.
- Web login and role management.
- Cloud synchronization.
- Course delivery like Moodle.
- Automatic scraping of paid course platforms.
- Complex BI dashboards.
- AI-generated summaries as mandatory feature.
- Mobile apps.

## Quality attributes

| Attribute | Requirement |
| --- | --- |
| Understandability | A senior admin/developer should understand the architecture quickly. |
| Maintainability | Domain/application logic should be testable without UI. |
| Privacy | Local-first, no telemetry, no silent upload. |
| Recoverability | Backup before destructive restore/delete operations. |
| Portability | Data should be exportable as JSON/Markdown/CSV. |
| Traceability | Requirements, issues, tests and docs should be linked. |
