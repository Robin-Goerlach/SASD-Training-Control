# Changelog

## 0.1.3 - 2026-07-03

### Fixed

- Added a defensive compile exclusion for stale `tests/Sasd.TrainingControl.Application.Tests/AppPathServiceTests.cs`.
- Added cleanup scripts for files left behind when extracting generated ZIP packages over an existing repository.
- Kept `AppPathServiceTests` in `Sasd.TrainingControl.Infrastructure.Tests`, preserving the architecture rule that Application tests do not depend on Infrastructure.

## 0.1.2 - 2026-07-03

### Fixed

- Hardened WPF namespace handling to avoid `Application` namespace/type collisions.
- Moved `MainWindow` into `Sasd.TrainingControl.App.Views`.
- Updated `MainWindow.xaml` `x:Class` to `Sasd.TrainingControl.App.Views.MainWindow`.
- Added explicit WPF aliases for `System.Windows.Application` and `System.Windows.Window`.
- Removed the unnecessary Infrastructure project reference from `Application.Tests`.

### Added

- Added `WpfUserMessageService` as the WPF implementation of `IUserMessageService`.
- Added `scripts/audit_wpf_namespace_safety.ps1` and `.sh`.
- Build scripts now run WPF namespace and AppData audits before restore/build.
- Added `docs/architecture/080_WPF_Namespace_Safety.md`.


## 2026-07-03 - Build fix 0.1.1

### Fixed
- Resolved WPF namespace conflict in `App.xaml.cs` by aliasing `System.Windows.Application`.
- Added missing infrastructure project reference to `Sasd.TrainingControl.Application.Tests` for local AppData path tests.


## 0.1.0-codebase-draft - 2026-07-03

### Added

- Initial .NET 8 solution for SASD-Training-Control.
- WPF desktop shell with dashboard, course list and quick-add action.
- CLI diagnostics tool with standardized SASD console output.
- Domain model for courses, providers, skills, learning links, notes, certificates, projects, job applications and learning tasks.
- Application service layer for course creation, progress changes and search.
- SQLite database initializer and course repository.
- AppData path standard: `%LocalAppData%\SASD-GmbH\SASD-Training-Control`.
- File logger with redaction helper.
- Manual ZIP backup service skeleton.
- JSON export service skeleton.
- Sample data seeder.
- xUnit test projects for Domain, Application and Infrastructure.
- Build, test and AppData audit scripts for PowerShell and Bash.
- Repository reuse review document.

### Notes

- The codebase has been prepared without direct `dotnet build` validation in this environment because the .NET SDK is not installed here.
- The GitHub repositories were reviewed through the web interface; direct cloning from inside the container was not available.
