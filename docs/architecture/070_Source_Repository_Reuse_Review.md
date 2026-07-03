# Source Repository Reuse Review

Date: 2026-07-03  
Product: SASD-Training-Control

## Purpose

This document records which existing SASD repositories influenced the initial SASD-Training-Control codebase and which decisions were taken to avoid repeating inconsistencies.

## Important limitation

The repository was prepared from the visible public GitHub structure and the already documented SASD standards. The execution container could not clone GitHub repositories directly because DNS/network access was unavailable. Therefore, this repository does not blindly copy files from other repositories. It consolidates proven patterns and rebuilds the required code in a clean, product-specific structure.

## Repositories used as design and structure references

| Repository | Reused idea | Concrete result in this repository |
|---|---|---|
| SASD-Prompt-Manager | Domain/Application/Infrastructure/App separation, categories, tags, projects, export/import, backup, scripts | Four-layer solution, course service, repository abstractions, build/test/audit scripts |
| SASD-Scientific-Language-Learning | Local-first .NET/WPF architecture and SQLite direction | WPF app, SQLite infrastructure, local AppData standard |
| SASD-Workbench | Documentation, attachments, templates, tags, search, export and backup thinking | Attachment directories, backup/export concepts, docs structure |
| SASD-TaskHost-Local | Tasks, priorities, due dates, local SQLite task thinking | LearningTask domain object and priority/status model |
| SASD-Freelancer-LaunchPad | Link between skills, opportunities and applications | JobApplication domain object and planned course/application relations |
| SASD-Health-Research-Notebook | Privacy-conscious local notes and export control | logging redaction, local-first principle, export caution |
| SASD-Feed-Reader / LinkLedger | Curated links, source comments, duplicate prevention | LearningLink domain object and future link management |
| sasd-toolbox-dotnet | Reusable utility idea | path/logging/result helpers kept product-local for now; extraction can happen later |

## Reuse decision

The initial codebase intentionally keeps all reusable helpers inside this repository. Once the patterns are stable across two or three SASD desktop projects, the following code could be extracted into `sasd-toolbox-dotnet`:

- `AppPathService` base implementation
- `IAppLogger` and file/console logger
- `LogRedactor`
- `Result<T>`
- backup manifest helper
- SQLite migration runner
- console status writer

## Consistency decisions

### AppData

New SASD desktop projects shall use:

```text
%LocalAppData%\SASD-GmbH\SASD-Training-Control\
```

Legacy paths such as `%AppData%\SASD\...` or mixed folder names are not allowed in new code.

### Console output

Console output must use the format:

```text
[2026-07-03T12:34:56.0000000Z] [INF] [Source] Message
```

No domain or application service code should call `Console.WriteLine` directly.

### Logging

Technical logs go through `IAppLogger`; user-visible messages go through `IUserMessageService`. Sensitive contents are redacted before file logging.
