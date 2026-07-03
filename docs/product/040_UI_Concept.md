# UI Concept

## UI goal

The UI should make training management feel like a small professional productivity tool, not like a school LMS. It should quickly answer:

- What am I learning?
- Why am I learning it?
- Which skills and job applications does it support?
- What is still open?
- Which evidence/certificates do I have?

## Main navigation

Planned navigation:

```text
Dashboard
Courses
Providers
Skills
Projects
Applications
Links
Notes
Certificates
Tasks
Reports
Imports / Exports
Settings
```

This matches the current dashboard mockup.

## Dashboard

Dashboard cards:

| Card | Content |
| --- | --- |
| My Courses | Total, planned, in progress, completed. |
| Learning Time | Total logged hours, this month, trend. |
| Skills | Tracked skills by level. |
| Certificates | Available certificates and expiring certificates. |
| Applications | Active job applications and skill-gap count. |

Dashboard lists:

- recent courses,
- top skills,
- upcoming tasks,
- recent notes,
- recent links,
- quick add actions.

## Courses view

The courses view should provide:

- searchable table/list,
- filters by provider/status/priority/skill/project/application,
- columns for title, provider, status, progress, priority, last activity,
- quick actions: add note, add link, add certificate, mark completed,
- detail pane or edit dialog.

## Course detail view

Sections:

1. Overview.
2. Provider and main URL.
3. Status/progress/time.
4. Skills.
5. Projects.
6. Job applications.
7. Course contents/modules.
8. Links.
9. Notes.
10. Certificates/attachments.
11. Tasks.

## Providers view

Manage sources such as:

- O'Reilly,
- LinkedIn Learning,
- Udemy,
- Microsoft Learn,
- Red Hat,
- books,
- YouTube,
- GitHub,
- internal SASD documents.

## Skills view

Display:

- skill name,
- category,
- current level,
- target level,
- linked courses,
- linked applications,
- evidence/certificates,
- gap status.

## Projects view

Purpose:

- connect training to SASD projects,
- show which courses support a project,
- prepare portfolio explanations.

Example projects:

- SASD-Prompt-Manager,
- LogSink,
- SASD-Workbench,
- SASD-Training-Control.

## Applications view

Purpose:

- connect target jobs or project opportunities to required skills,
- show training evidence,
- identify gaps,
- create interview/application reports.

## Links view

Purpose:

- store course links, documentation links, GitHub repositories and articles,
- detect duplicates,
- tag resources,
- link resources to courses, skills and projects.

## Notes view

Purpose:

- search all notes,
- filter by course/project/application/skill,
- mark notes as private or exportable,
- keep comments and lessons learned.

## Certificates view

Purpose:

- list certificates and proof documents,
- show issuing provider,
- show course relation,
- manage expiration dates,
- attach local PDF/image proof.

## Tasks view

Purpose:

- track learning tasks,
- due dates,
- priorities,
- next actions for applications and projects.

## Reports view

Reports:

- training summary,
- skill matrix,
- application preparation report,
- project learning report,
- certificate overview,
- course inventory.

## Settings view

Settings should show:

- application version,
- data path,
- database path,
- backup folder,
- export folder,
- log folder,
- privacy/export warnings,
- backup settings,
- theme options later.

## UI design principles

- Keep the first version functional and clean.
- Avoid visual noise.
- Make filters obvious.
- Avoid hiding important status fields.
- Use review/preview before export.
- Warn before destructive operations.
