# Changelog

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
