# ADR-0002: AppData and File Storage Standard

## Status

Accepted for new SASD desktop applications.

## Context

Several SASD projects use local files, JSON settings, SQLite databases, backups, logs or exports. Some projects have used different paths, for example `SASD`, `SASD-GmbH`, `%AppData%`, `%LocalAppData%` or direct product-specific names. This creates confusion, makes support harder and complicates migration between tools.

SASD-Training-Control must define a consistent standard before implementation starts.

## Decision

All local application data for SASD-Training-Control shall be stored below:

```text
%LocalAppData%\SASD-GmbH\SASD-Training-Control\
```

The internal folder layout shall be:

```text
%LocalAppData%\SASD-GmbH\SASD-Training-Control\
  data\
    training-control.db
  config\
    settings.json
    ui-state.json
    export-profiles.json
  attachments\
    certificates\
    course-material\
    screenshots\
    other\
  exports\
    markdown\
    csv\
    json\
    pdf\
  backups\
    manual\
    automatic\
  logs\
  cache\
```

## Path rules

1. New code must not hardcode `%AppData%`, `%LocalAppData%` or absolute paths.
2. All paths must be resolved through a central path service.
3. The company folder name is exactly `SASD-GmbH`.
4. The product folder name is exactly `SASD-Training-Control`.
5. Real local user data must never be committed to Git.
6. Only sample data, templates and schema drafts may be committed.
7. Attachments are stored as files; metadata is stored in SQLite.
8. Backups are stored as ZIP archives with manifest files.
9. Exports are stored separately from backups.
10. Cache files must be disposable.

## C# access pattern

The implementation should use:

```csharp
Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
```

and combine it with the fixed relative path:

```text
SASD-GmbH/SASD-Training-Control
```

## Standard service

A central service shall expose paths such as:

```csharp
public interface IAppPathService
{
    string BaseDirectory { get; }
    string DataDirectory { get; }
    string ConfigDirectory { get; }
    string AttachmentDirectory { get; }
    string ExportDirectory { get; }
    string BackupDirectory { get; }
    string LogDirectory { get; }
    string CacheDirectory { get; }
}
```

## Legacy paths

The following forms are considered legacy for new projects:

```text
%AppData%\SASD\...
%AppData%\SASD-GmbH\...
%LocalAppData%\SASD\...
%LocalAppData%\Sasd.SecretManager\...
```

Existing older projects do not need to be changed immediately, but new projects should not introduce additional inconsistency.

## Migration policy

Version 1 does not need automatic migration from older paths because SASD-Training-Control is a new product. However, the repository includes audit scripts to detect accidental use of legacy paths.

## Acceptance criteria

- A path service exists.
- All production code obtains paths through the path service.
- Tests verify the expected company and product folder names.
- Audit scripts report path strings that should be reviewed.
- README and architecture documents describe the same path standard.
