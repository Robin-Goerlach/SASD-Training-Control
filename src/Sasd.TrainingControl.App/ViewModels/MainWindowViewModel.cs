// File: App/ViewModels/MainWindowViewModel.cs
// Purpose: Dashboard and course overview view model.
// Date: 2026-07-03

using System.Collections.ObjectModel;
using System.Windows.Input;
using Sasd.TrainingControl.Application.Abstractions;
using Sasd.TrainingControl.Application.Courses;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.App.ViewModels;

public sealed class MainWindowViewModel : ObservableObject
{
    private readonly CourseService _courseService;
    private readonly IAppPathService _paths;
    private readonly IAppLogger _logger;
    private readonly IUserMessageService _messages;
    private string _statusMessage = "Ready";
    private DashboardSummaryDto _summary = new(0, 0, 0, 0, 0, 0);

    public MainWindowViewModel(CourseService courseService, IAppPathService paths, IAppLogger logger, IUserMessageService messages)
    {
        _courseService = courseService;
        _paths = paths;
        _logger = logger;
        _messages = messages;
        RefreshCommand = new RelayCommand(_ => LoadAsync());
        QuickAddCourseCommand = new RelayCommand(_ => QuickAddCourseAsync());
    }

    public ObservableCollection<CourseListItemViewModel> Courses { get; } = new();
    public ICommand RefreshCommand { get; }
    public ICommand QuickAddCourseCommand { get; }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public DashboardSummaryDto Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public string DatabasePath => _paths.DatabasePath;

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        Summary = await _courseService.GetDashboardSummaryAsync(cancellationToken).ConfigureAwait(true);
        var courses = await _courseService.SearchAsync(new CourseSearchCriteria(MaxResults: 25), cancellationToken).ConfigureAwait(true);
        Courses.Clear();
        foreach (var course in courses)
        {
            Courses.Add(new CourseListItemViewModel(course));
        }

        StatusMessage = $"Loaded {Courses.Count} courses from local SQLite database.";
    }

    private async Task QuickAddCourseAsync()
    {
        var result = await _courseService.CreateCourseAsync(new CreateCourseRequest(
            "New training course",
            "Manual Entry",
            null,
            "Inbox",
            "Created from Quick Add. Please edit details later.",
            Priority.Medium,
            null,
            null)).ConfigureAwait(true);

        if (result.IsFailure)
        {
            StatusMessage = result.Error ?? "Could not create course.";
            _logger.Warning(StatusMessage);
            _messages.ShowWarning(StatusMessage);
            return;
        }

        await LoadAsync().ConfigureAwait(true);
    }
}
