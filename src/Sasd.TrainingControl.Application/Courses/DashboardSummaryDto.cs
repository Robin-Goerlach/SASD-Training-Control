// File: Application/Courses/DashboardSummaryDto.cs
// Purpose: Dashboard counters for the start page.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Application.Courses;

public sealed record DashboardSummaryDto(
    int CourseCount,
    int PlannedCount,
    int InProgressCount,
    int CompletedCount,
    double LoggedHours,
    int HighPriorityCount);
