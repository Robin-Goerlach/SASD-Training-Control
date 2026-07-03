# ADR-0003: Logging and User Messages

## Status

Accepted for initial implementation.

## Context

SASD projects have used different approaches for messages and diagnostics: `Console.WriteLine`, `Debug.WriteLine`, `MessageBox.Show`, PowerShell output, custom loggers and direct exception messages. This makes behavior inconsistent and risks leaking private data into logs.

SASD-Training-Control stores personal and business-relevant information: notes about learning gaps, job applications, certificates, course comments and project relevance. Technical diagnostics must be helpful but privacy-aware.

## Decision

The application shall separate **technical logging** from **user-facing messages**.

## Technical logging

Technical logging is for developers, diagnostics and support. It must use an abstraction:

```csharp
public interface IAppLogger
{
    void Trace(string message);
    void Debug(string message);
    void Information(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
}
```

The default implementation writes to log files below:

```text
%LocalAppData%\SASD-GmbH\SASD-Training-Control\logs\
```

Suggested log line format:

```text
[2026-07-03T12:34:56Z] [INF] [BackupService] Backup created successfully.
[2026-07-03T12:35:10Z] [WRN] [ImportService] 2 duplicate links skipped.
[2026-07-03T12:35:42Z] [ERR] [DatabaseMigrator] Migration failed.
```

## User-facing messages

User-facing messages are for information, warnings, confirmations and errors inside the UI. They must use a separate abstraction:

```csharp
public interface IUserMessageService
{
    void ShowInfo(string message);
    void ShowWarning(string message);
    void ShowError(string message);
    bool Confirm(string message);
}
```

Domain and application code must not call WPF dialogs directly.

## Layer rules

| Layer | Console output? | Logging? | User messages? |
| --- | --- | --- | --- |
| Domain | No | No direct logger by default | No |
| Application | No | Via `IAppLogger` only where useful | No direct UI calls |
| Infrastructure | No | Via `IAppLogger` | No |
| App/UI | No direct technical logs where avoidable | May use logger for UI startup/errors | Via `IUserMessageService` |
| Scripts/CLI | Yes, standardized | Optional log file | Not applicable |

## Redaction rules

The following must not be logged:

- full private notes,
- full certificate contents,
- attached file contents,
- complete job application notes,
- passwords, tokens, cookies or API keys,
- full export contents,
- full local user names or private paths when avoidable,
- sensitive comments about employers, recruiters or interviews.

Log metadata instead:

```text
Good: Certificate file imported. AttachmentId=42, CourseId=17
Bad:  Full certificate text or local personal folder path
```

## Severity levels

| Level | Use |
| --- | --- |
| Trace | Very detailed diagnostics; usually off. |
| Debug | Developer diagnostics. |
| Information | Normal lifecycle events such as startup, backup created, import finished. |
| Warning | Recoverable issues such as skipped duplicates or missing optional file. |
| Error | Failed operation or unexpected exception. |

## Acceptance criteria

- No `Console.WriteLine` in production app projects except explicit CLI/scripts.
- Domain project has no UI dependency.
- User messages go through `IUserMessageService`.
- Logging goes through `IAppLogger`.
- Log directory follows ADR-0002.
- Redaction rules are tested for export/import and backup failures.
