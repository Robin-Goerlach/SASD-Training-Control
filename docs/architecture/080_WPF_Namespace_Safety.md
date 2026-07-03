# WPF Namespace Safety Standard

**Project:** SASD-Training-Control  
**Date:** 2026-07-03  
**Status:** Accepted for v0.1.x

## 1. Problem

SASD-Training-Control follows a Clean Architecture style with the projects:

```text
Sasd.TrainingControl.Domain
Sasd.TrainingControl.Application
Sasd.TrainingControl.Infrastructure
Sasd.TrainingControl.App
```

This is a useful structure, but it creates a recurring WPF risk: the namespace
`Sasd.TrainingControl.Application` can collide with the WPF framework type
`System.Windows.Application`.

The following code is therefore unsafe in WPF entry point files:

```csharp
public partial class App : Application
{
}
```

The compiler may interpret `Application` as the project namespace
`Sasd.TrainingControl.Application` instead of the WPF base class.

## 2. Mandatory rule for App.xaml.cs

The WPF application base class must always be referenced via an explicit alias:

```csharp
using WpfApplication = System.Windows.Application;

namespace Sasd.TrainingControl.App;

public partial class App : WpfApplication
{
}
```

This rule is mandatory for all SASD WPF applications that use an `Application`
project or namespace.

## 3. View and ViewModel namespace separation

Views and ViewModels must not live in the root `Sasd.TrainingControl.App`
namespace.

Required structure:

```text
src/Sasd.TrainingControl.App/
  App.xaml
  App.xaml.cs
  AppBootstrapper.cs
  Views/
    MainWindow.xaml
    MainWindow.xaml.cs
  ViewModels/
    MainWindowViewModel.cs
    CourseListItemViewModel.cs
  Services/
    WpfUserMessageService.cs
```

Required namespaces:

```csharp
namespace Sasd.TrainingControl.App.Views;
namespace Sasd.TrainingControl.App.ViewModels;
namespace Sasd.TrainingControl.App.Services;
```

## 4. XAML class names

`App.xaml` must reference the root app class:

```xml
<Application x:Class="Sasd.TrainingControl.App.App" />
```

`MainWindow.xaml` must reference the view namespace:

```xml
<Window x:Class="Sasd.TrainingControl.App.Views.MainWindow" />
```

## 5. Application-layer using rules in WPF

The WPF project may reference the Application project, but it must not import the
root namespace broadly:

```csharp
// Do not use this in WPF files:
using Sasd.TrainingControl.Application;
```

Use specific sub-namespaces instead:

```csharp
using Sasd.TrainingControl.Application.Courses;
using Sasd.TrainingControl.Application.Abstractions;
```

This keeps namespace resolution predictable and avoids collisions with framework
classes.

## 6. User messages versus technical logging

Technical logging and user-facing messages are separate concepts.

Required interfaces:

```csharp
IAppLogger           // technical log messages
IUserMessageService  // user-facing dialogs/notifications
```

The WPF implementation is:

```text
src/Sasd.TrainingControl.App/Services/WpfUserMessageService.cs
```

The ViewModel depends on the abstraction, not directly on `MessageBox`.

## 7. Project reference direction

Test project references must follow the intended scope:

```text
Domain.Tests          -> Domain
Application.Tests     -> Application + Domain
Infrastructure.Tests  -> Infrastructure + Application + Domain
```

`Application.Tests` must not reference `Infrastructure` unless a test explicitly
intends to verify cross-layer composition. Path handling and file-system tests
belong in `Infrastructure.Tests`.

## 8. Audit scripts

The repository includes a namespace safety audit:

```powershell
.\scripts\audit_wpf_namespace_safety.ps1
```

```bash
./scripts/audit_wpf_namespace_safety.sh
```

The build scripts run this audit before `dotnet restore` and `dotnet build`.

The audit checks for:

- `App : Application` without alias.
- broad `using Sasd.TrainingControl.Application;` imports in WPF files.
- `MainWindow` in the root app namespace.
- mismatching `x:Class` values in `App.xaml` and `Views/MainWindow.xaml`.

## 9. Acceptance criteria

- `App.xaml.cs` inherits from `WpfApplication` alias.
- `Views/MainWindow.xaml.cs` inherits from explicit WPF Window alias.
- `MainWindow.xaml` uses `Sasd.TrainingControl.App.Views.MainWindow`.
- ViewModels live under `Sasd.TrainingControl.App.ViewModels`.
- User messages go through `IUserMessageService`.
- `Application.Tests` does not depend on `Infrastructure`.
- `scripts/audit_wpf_namespace_safety.*` pass.
