# Coding Standards

## Goals

The code should be simple, explicit, maintainable and explainable. This is a small business/portfolio application, not a framework experiment.

## General principles

1. Prefer readable code over clever code.
2. Keep methods short enough to understand.
3. Avoid hidden global state.
4. Keep domain logic out of WPF code-behind.
5. Keep SQL out of the UI.
6. Keep path decisions in a central service.
7. Keep user messages separate from technical logging.
8. Add tests for business rules and path conventions.
9. Do not introduce dependencies without a reason.
10. Document decisions before they become accidental standards.

## C# conventions

- Enable nullable reference types.
- Use `PascalCase` for public members and types.
- Use `camelCase` for local variables and parameters.
- Use `_camelCase` for private fields.
- Prefer explicit domain names such as `LearningLink` over generic names such as `Item`.
- Avoid abbreviations unless common in the domain (`URL`, `CSV`, `PDF`, `SQL`).

## Comments

Use comments for intent, not for restating code.

Good:

```csharp
// Do not store attachments inside SQLite. Large files remain in the file system.
```

Bad:

```csharp
// Increase i by one.
i++;
```

Public interfaces and important domain types should use XML comments when the meaning is not obvious.

## Error handling

- Validate user input at the UI and application service boundary.
- Keep domain objects valid after construction.
- Use exceptions for unexpected infrastructure failures.
- Use result objects for expected validation failures where useful.
- Do not show raw exception messages directly to the user.

## Dependency direction

Allowed references:

```text
App -> Application -> Domain
App -> Infrastructure
Infrastructure -> Application
Infrastructure -> Domain
Tests -> any project under test
```

Not allowed:

```text
Domain -> Application
Domain -> Infrastructure
Domain -> App
Application -> App
Infrastructure -> App
```

## Data access

- Use repositories for persistence boundaries.
- Keep SQLite schema versioned.
- Use parameterized SQL only.
- Do not build SQL by string-concatenating user input.
- Repository tests should use temporary databases.

## JSON

- Use JSON only for settings, UI state, import/export and backup manifests.
- Include `schemaVersion` for all structured JSON formats.
- Do not duplicate the whole SQLite database into settings JSON.

## Security and privacy

- No telemetry in version 1.
- No cloud sync in version 1.
- No secrets in repository.
- No private notes in logs.
- No certificate contents in logs.
- Export preview before sharing reports.

## Commit message style

Suggested style:

```text
feat(domain): add course entity and status enum
docs(adr): define appdata storage standard
test(paths): verify SASD-GmbH local appdata layout
fix(import): skip duplicate course links safely
```
