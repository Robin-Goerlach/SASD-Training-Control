// File: App/AppBootstrapper.cs
// Purpose: Manual composition root without adding a DI container package for phase 1.
// Date: 2026-07-03

using Sasd.TrainingControl.App.Services;
using Sasd.TrainingControl.App.ViewModels;
using Sasd.TrainingControl.App.Views;
using Sasd.TrainingControl.Application.Courses;
using Sasd.TrainingControl.Infrastructure.Logging;
using Sasd.TrainingControl.Infrastructure.Paths;
using Sasd.TrainingControl.Infrastructure.Persistence;
using Sasd.TrainingControl.Infrastructure.Repositories;
using Sasd.TrainingControl.Infrastructure.Seed;

namespace Sasd.TrainingControl.App;

public sealed class AppBootstrapper
{
    public async Task<MainWindow> CreateMainWindowAsync(CancellationToken cancellationToken = default)
    {
        var paths = new AppPathService();
        paths.EnsureDirectories();
        var logger = new FileAppLogger(paths);
        var connectionFactory = new SqliteConnectionFactory(paths);
        var initializer = new DatabaseInitializer(paths, connectionFactory, logger);
        await initializer.InitializeAsync(cancellationToken).ConfigureAwait(true);

        var repository = new SqliteCourseRepository(connectionFactory);
        var courseService = new CourseService(repository, logger);
        await new SampleDataSeeder(courseService).SeedIfEmptyAsync(cancellationToken).ConfigureAwait(true);

        var messages = new WpfUserMessageService();
        var viewModel = new MainWindowViewModel(courseService, paths, logger, messages);
        await viewModel.LoadAsync(cancellationToken).ConfigureAwait(true);
        return new MainWindow(viewModel);
    }
}
