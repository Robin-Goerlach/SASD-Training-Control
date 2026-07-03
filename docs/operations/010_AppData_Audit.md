# AppData Path Audit

## Purpose

This audit prevents inconsistent local storage paths in SASD desktop projects.

## Standard for this project

```text
%LocalAppData%\SASD-GmbH\SASD-Training-Control\
```

## Strings to review

The audit scripts search for path-related terms such as:

```text
AppData
LocalAppData
ApplicationData
LocalApplicationData
SASD
SASD-GmbH
Sasd.SecretManager
%APPDATA%
%LOCALAPPDATA%
```

Search hits are not always errors. They must be reviewed. Documentation will contain some expected hits.

## Forbidden in production code

New production code should not introduce:

```text
%AppData%\SASD\
%LocalAppData%\SASD\
Sasd.SecretManager
hardcoded C:\Users\...
```

## Expected hits

Expected hits are allowed in:

- ADR documents,
- this audit document,
- test files verifying legacy detection,
- scripts themselves.

## Review process

Before release:

1. Run audit script.
2. Review all hits.
3. Move path logic into `IAppPathService` if needed.
4. Update ADR if standard changes.
5. Add tests for any new path category.
