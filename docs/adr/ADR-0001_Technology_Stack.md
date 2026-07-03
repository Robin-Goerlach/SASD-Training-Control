# ADR-0001: Technology Stack

## Status

Accepted for initial implementation.

## Context

SASD-Training-Control shall be a local-first desktop application for managing courses, training links, notes, skills, projects, job applications and certificates. The application should be understandable, maintainable and suitable as a portfolio project. It should avoid unnecessary cloud, Kubernetes or enterprise complexity in version 1.

Existing SASD projects already use C#, .NET, WPF/WinForms, SQLite, layered architecture and documentation-heavy workflows. This project should reuse those strengths and avoid introducing another unrelated technology stack.

## Decision

The initial stack is:

```text
C# / .NET 8 / WPF / SQLite / xUnit
```

## Rationale

### C#

C# matches the user's existing development background and SASD desktop-tool direction. It is suitable for robust local applications, clear domain models, repository interfaces and testable application services.

### .NET 8

.NET 8 is chosen as the stable long-term-support baseline. It is modern enough for current WPF desktop work and stable enough for a learning/portfolio project. .NET 9 can be evaluated later, but should not be the initial baseline unless the local development environment is already standardized on it.

### WPF

WPF is chosen because the planned application benefits from a richer UI than a simple CRUD WinForms tool:

- dashboard with cards and charts,
- navigation sidebar,
- course detail pages,
- filterable lists,
- reusable controls,
- future theming,
- better long-term UI separation with MVVM.

WinForms remains acceptable for small SASD tools, but WPF better matches the mockup and future product direction.

### SQLite

SQLite is chosen as the primary data store because the application is local-first and needs relational data:

- courses are linked to providers,
- courses are linked to skills,
- courses are linked to projects,
- courses are linked to job applications,
- courses have links, notes, tasks and certificates,
- attachments live in the file system but need database metadata.

A loose JSON-only storage approach would become fragile quickly.

### xUnit

xUnit is chosen for unit and application-level tests. Repository and migration tests can run against temporary SQLite databases.

## Consequences

### Positive

- Consistent with SASD desktop direction.
- Good fit for local Windows use.
- Strong separation between domain, application and infrastructure.
- SQLite keeps deployment simple.
- Easy to explain in interviews.

### Negative

- WPF requires more structure than a quick WinForms CRUD app.
- UI tests are harder than domain/application tests.
- SQLite migrations must be handled deliberately.
- Cross-platform desktop support is not a goal in version 1.

## Alternatives considered

| Alternative | Reason not chosen initially |
| --- | --- |
| WinForms | Faster for simple CRUD, but weaker for planned dashboard and richer UI. |
| Avalonia | Cross-platform, but adds learning overhead and less alignment with existing SASD tools. |
| Web app | Useful later, but local desktop is simpler and more private for version 1. |
| JSON-only storage | Too weak for relational data and reporting. |
| PostgreSQL/MariaDB | Too heavy for a local single-user tool. |
| Electron/Tauri | Unnecessary extra stack for this project. |

## Follow-up tasks

- Create a compiling .NET 8 solution.
- Add WPF shell and MVVM baseline.
- Add SQLite infrastructure package.
- Add test projects.
- Document build requirements in README.
