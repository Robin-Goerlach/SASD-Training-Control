# Logging and User Messages

This document operationalizes ADR-0003.

## Message types

SASD-Training-Control has two separate message channels:

1. **Technical log messages** for diagnostics.
2. **User-facing messages** for the WPF interface.

They must not be mixed.

## Technical log examples

Good log messages:

```text
[INF] Application started. Version=0.1.0
[INF] Database initialized. SchemaVersion=1
[INF] Course created. CourseId=12 ProviderId=3
[WRN] Duplicate link skipped. ExistingLinkId=44
[ERR] Backup failed. Reason=IOException
```

Bad log messages:

```text
[INF] Full private note body: ...
[INF] Certificate text: ...
[INF] Full recruiter note: ...
[ERR] C:\Users\Robin\VeryPrivateFolder\certificate.pdf failed
```

## User-facing examples

Good UI messages:

```text
The course was saved.
The link already exists and was not added again.
The backup could not be created. Please check the selected backup folder.
This export may contain private notes. Review the preview before sharing it.
```

Bad UI messages:

```text
SQLite error 19 constraint failed at line 241.
System.NullReferenceException: Object reference not set to an instance of an object.
```

## Confirmation messages

Destructive operations require confirmation:

- delete course,
- delete provider with courses,
- delete certificate metadata,
- remove attachment file,
- restore backup,
- clear all completed tasks,
- bulk import overwrite.

## Redaction checklist

Before adding a log statement, check whether the message includes:

- personal notes,
- job application details,
- certificate text,
- full local paths,
- access tokens,
- full external URLs with private query parameters,
- personal names not necessary for diagnostics.

If yes, log IDs/counts/status instead.
