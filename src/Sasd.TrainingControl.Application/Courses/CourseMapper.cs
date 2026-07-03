// File: Application/Courses/CourseMapper.cs
// Purpose: Converts domain entities to application DTOs.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Entities;

namespace Sasd.TrainingControl.Application.Courses;

public static class CourseMapper
{
    public static CourseDto ToDto(Course course) => new(
        course.Id,
        course.Title,
        course.ProviderId,
        course.ProviderNameSnapshot,
        course.MainUrl,
        course.Description,
        course.Category,
        course.Status,
        course.Priority,
        course.ProgressPercent,
        course.EstimatedHours,
        course.LoggedHours,
        course.StartDate,
        course.CompletedDate,
        course.InternalComment);
}
