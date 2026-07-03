# Requirements Traceability

## Purpose

This document maps requirements from the Lastenheft/Pflichtenheft to implementation areas and tests.

## Requirement map draft

| Requirement | Source | Implementation area | Test area | Status |
| --- | --- | --- | --- | --- |
| Manage courses | Lastenheft/Pflichtenheft | Course module | Domain/Application/Repository tests | Planned |
| Manage providers | Lastenheft/Pflichtenheft | Provider module | Repository/Application tests | Planned |
| Manage skills | Lastenheft/Pflichtenheft | Skill module | Domain/Application tests | Planned |
| Link courses to projects | Lastenheft/Pflichtenheft | Project linkage | Application tests | Planned |
| Link courses to job applications | Lastenheft/Pflichtenheft | Application linkage | Application tests | Planned |
| Manage learning links | Tool analysis/Lastenheft | Link module | Duplicate URL tests | Planned |
| Manage notes and comments | Tool analysis/Lastenheft | Note module | Visibility/export tests | Planned |
| Manage certificates | Lastenheft/Pflichtenheft | Certificate module | Attachment tests | Planned |
| Manage tasks | Lastenheft/Pflichtenheft | Task module | Domain/Application tests | Planned |
| Export Markdown/CSV/JSON | Pflichtenheft | Reporting/export services | Export tests | Planned |
| Backup/restore | Pflichtenheft | Backup service | Backup/restore tests | Planned |
| Local AppData standard | ADR-0002 | Path service | Path tests/audit script | Planned |
| Unified logging | ADR-0003 | Logger + message service | Redaction/log tests | Planned |
| SQLite primary storage | ADR-0004 | Persistence layer | Migration/repository tests | Planned |

## Rule

Every implemented feature should eventually have:

1. requirement reference,
2. design reference,
3. implementation files,
4. automated or manual test reference,
5. changelog entry.
