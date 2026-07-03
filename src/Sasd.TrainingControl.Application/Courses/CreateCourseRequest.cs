// File: Application/Courses/CreateCourseRequest.cs
// Purpose: Use-case request for creating a managed course.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Application.Courses;

public sealed record CreateCourseRequest(
    string Title,
    string? ProviderName = null,
    string? MainUrl = null,
    string? Category = null,
    string? Description = null,
    Priority Priority = Priority.Medium,
    double? EstimatedHours = null,
    string? InternalComment = null);
