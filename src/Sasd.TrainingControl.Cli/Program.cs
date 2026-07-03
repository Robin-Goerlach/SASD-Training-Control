// File: Cli/Program.cs
// Purpose: Small CLI for initialization, diagnostics and standardized console output checks.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Courses;
using Sasd.TrainingControl.Domain.Enums;
using Sasd.TrainingControl.Infrastructure.Logging;
using Sasd.TrainingControl.Infrastructure.Paths;
using Sasd.TrainingControl.Infrastructure.Persistence;
using Sasd.TrainingControl.Infrastructure.Repositories;

var paths = new AppPathService();
paths.EnsureDirectories();
var logger = new FileAppLogger(paths);
var console = new ConsoleStatusWriter();
var connectionFactory = new SqliteConnectionFactory(paths);
var initializer = new DatabaseInitializer(paths, connectionFactory, logger);
await initializer.InitializeAsync();
var repository = new SqliteCourseRepository(connectionFactory);
var service = new CourseService(repository, logger);

var command = args.Length == 0 ? "status" : args[0].Trim().ToLowerInvariant();
switch (command)
{
    case "status":
        var summary = await service.GetDashboardSummaryAsync();
        console.Info("TrainingControlCli", $"Database: {paths.DatabasePath}");
        console.Info("TrainingControlCli", $"Courses={summary.CourseCount}, InProgress={summary.InProgressCount}, Completed={summary.CompletedCount}");
        break;

    case "add-course":
        var title = args.Length >= 2 ? string.Join(' ', args.Skip(1)) : "New CLI course";
        var result = await service.CreateCourseAsync(new CreateCourseRequest(title, "CLI", null, "Inbox", null, Priority.Medium));
        if (result.IsFailure)
        {
            console.Error("TrainingControlCli", result.Error ?? "Unknown error");
            return 2;
        }

        console.Info("TrainingControlCli", $"Course created: {result.Value!.Title} (id {result.Value.Id})");
        break;

    default:
        console.Warning("TrainingControlCli", "Supported commands: status, add-course <title>");
        return 1;
}

return 0;
