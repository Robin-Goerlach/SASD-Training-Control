// File: Application/Courses/CourseSearchCriteria.cs
// Purpose: Search and filter criteria for course lists.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Application.Courses;

public sealed record CourseSearchCriteria(
    string? SearchText = null,
    CourseStatus? Status = null,
    Priority? Priority = null,
    string? Category = null,
    int MaxResults = 200);
