// File: Application/Courses/ICourseRepository.cs
// Purpose: Persistence contract for Course entities.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Entities;

namespace Sasd.TrainingControl.Application.Courses;

public interface ICourseRepository
{
    Task AddAsync(Course course, CancellationToken cancellationToken = default);
    Task UpdateAsync(Course course, CancellationToken cancellationToken = default);
    Task<Course?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Course>> SearchAsync(CourseSearchCriteria criteria, CancellationToken cancellationToken = default);
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
}
