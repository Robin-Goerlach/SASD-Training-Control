// File: App/ViewModels/CourseListItemViewModel.cs
// Purpose: Course row model for WPF binding.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Courses;

namespace Sasd.TrainingControl.App.ViewModels;

public sealed class CourseListItemViewModel
{
    public CourseListItemViewModel(CourseDto dto)
    {
        Id = dto.Id;
        Title = dto.Title;
        Provider = dto.ProviderName ?? "—";
        Status = dto.Status.ToString();
        Priority = dto.Priority.ToString();
        Progress = dto.ProgressPercent;
        Category = dto.Category ?? "Uncategorized";
        LoggedHours = dto.LoggedHours;
    }

    public long Id { get; }
    public string Title { get; }
    public string Provider { get; }
    public string Status { get; }
    public string Priority { get; }
    public int Progress { get; }
    public string Category { get; }
    public double LoggedHours { get; }
}
