// File: Application/Courses/CourseDto.cs
// Purpose: DTO used by the UI, exports and application services.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Application.Courses;

public sealed record CourseDto(
    long Id,
    string Title,
    long? ProviderId,
    string? ProviderName,
    string? MainUrl,
    string? Description,
    string? Category,
    CourseStatus Status,
    Priority Priority,
    int ProgressPercent,
    double? EstimatedHours,
    double LoggedHours,
    DateOnly? StartDate,
    DateOnly? CompletedDate,
    string? InternalComment);
