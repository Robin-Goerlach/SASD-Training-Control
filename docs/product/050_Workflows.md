# Main Workflows

## Workflow 1: Add a new course

1. Open Courses.
2. Click New Course.
3. Enter title, provider and main URL.
4. Select category/status/priority.
5. Add initial skills.
6. Optionally link to project or job application.
7. Save.
8. Application checks for duplicate URL.
9. Dashboard and course list update.

## Workflow 2: Add course contents

1. Open course detail.
2. Open Contents/Modules section.
3. Add module or lesson title.
4. Add short summary or comment.
5. Optionally mark module as completed.

## Workflow 3: Add follow-up link

1. Open course, skill, project or application.
2. Add learning link.
3. Enter URL, title, type and relevance.
4. Add tags and comments.
5. Save.
6. Duplicate URL detection runs.

## Workflow 4: Add learning note

1. Open related object.
2. Add note.
3. Select note type: summary, comment, warning, interview prep, code snippet, question.
4. Select visibility: private, internal, exportable.
5. Save.

## Workflow 5: Attach certificate

1. Open completed course.
2. Add certificate.
3. Enter issuer and issue date.
4. Select proof file.
5. Application copies file to attachments.
6. Metadata is stored in SQLite.
7. Course flag `certificate available` updates.

## Workflow 6: Prepare job application

1. Create or open job application.
2. Add required skills.
3. Link matching completed/in-progress courses.
4. Review missing skills.
5. Add tasks for gaps.
6. Export application preparation report.

## Workflow 7: Backup

1. Open Settings or Backup command.
2. Click Create Backup.
3. Application validates database and attachment folder.
4. ZIP archive is created with manifest.
5. User receives summary.

## Workflow 8: Restore

1. Select backup ZIP.
2. Application validates manifest.
3. User confirms destructive operation.
4. Current state is backed up first.
5. Restore runs in temporary folder.
6. Application switches to restored state if validation succeeds.

## Workflow 9: Export training summary

1. Open Reports.
2. Select report type.
3. Choose filters: skill, project, application, status.
4. Preview export.
5. Confirm output path.
6. Export Markdown/CSV/JSON.

## Workflow 10: Review stale trainings

1. Open Courses.
2. Filter by `Paused`, `Planned`, or no activity.
3. Review courses one by one.
4. Mark as continue, archive, reject or plan task.
5. Dashboard statistics update.
