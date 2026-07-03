# Build Fix 2026-07-03: stale `AppPathServiceTests.cs` in Application.Tests

## Problem

A local build can fail with:

```text
tests/Sasd.TrainingControl.Application.Tests\AppPathServiceTests.cs(5,28):
error CS0234: The type or namespace name 'Infrastructure' does not exist
in the namespace 'Sasd.TrainingControl'
```

## Cause

`AppPathService` is an Infrastructure concern. Its test belongs in:

```text
tests/Sasd.TrainingControl.Infrastructure.Tests/AppPathServiceTests.cs
```

An older generated package accidentally placed a copy below:

```text
tests/Sasd.TrainingControl.Application.Tests/AppPathServiceTests.cs
```

When a new ZIP package is extracted over an existing working tree, ZIP extraction does not delete files that were removed in the newer package. SDK-style C# projects compile all `*.cs` files in a project directory by default, so the stale file is still compiled.

## Fix

The current repository contains two protections:

1. `Application.Tests.csproj` explicitly excludes `AppPathServiceTests.cs`.
2. `scripts/cleanup_stale_files.ps1` and `scripts/cleanup_stale_files.sh` remove known stale generated files.

## Recommended local command

```powershell
.\scripts\cleanup_stale_files.ps1
dotnet clean
dotnet restore
dotnet build
dotnet test
```

## Architectural decision

Application tests must not depend on Infrastructure. Infrastructure-specific tests remain in `Sasd.TrainingControl.Infrastructure.Tests`.
