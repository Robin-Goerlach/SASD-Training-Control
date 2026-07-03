// File: Application/Courses/CourseService.cs
// Purpose: Coordinates course-related use cases.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Abstractions;
using Sasd.TrainingControl.Domain.Common;
using Sasd.TrainingControl.Domain.Entities;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Application.Courses;

public sealed class CourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IAppLogger _logger;

    public CourseService(ICourseRepository courseRepository, IAppLogger logger)
    {
        _courseRepository = courseRepository;
        _logger = logger;
    }

    public async Task<Result<CourseDto>> CreateCourseAsync(CreateCourseRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result<CourseDto>.Failure("Course title must not be empty.");
        }

        var course = new Course(request.Title);
        course.SetProvider(null, request.ProviderName);
        course.SetMainUrl(request.MainUrl);
        course.SetCategory(request.Category);
        course.SetDescription(request.Description);
        course.SetPriority(request.Priority);
        course.SetEstimatedHours(request.EstimatedHours);
        course.SetInternalComment(request.InternalComment);

        await _courseRepository.AddAsync(course, cancellationToken).ConfigureAwait(false);
        _logger.Information($"Created course '{course.Title}' with id {course.Id}.");
        return Result<CourseDto>.Success(CourseMapper.ToDto(course));
    }

    public async Task<Result<CourseDto>> SetProgressAsync(long courseId, int progressPercent, CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(courseId, cancellationToken).ConfigureAwait(false);
        if (course is null)
        {
            return Result<CourseDto>.Failure($"Course with id {courseId} was not found.");
        }

        course.SetProgress(progressPercent);
        await _courseRepository.UpdateAsync(course, cancellationToken).ConfigureAwait(false);
        return Result<CourseDto>.Success(CourseMapper.ToDto(course));
    }

    public async Task<Result<CourseDto>> ChangeStatusAsync(long courseId, CourseStatus status, CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(courseId, cancellationToken).ConfigureAwait(false);
        if (course is null)
        {
            return Result<CourseDto>.Failure($"Course with id {courseId} was not found.");
        }

        course.SetStatus(status);
        await _courseRepository.UpdateAsync(course, cancellationToken).ConfigureAwait(false);
        return Result<CourseDto>.Success(CourseMapper.ToDto(course));
    }

    public async Task<IReadOnlyList<CourseDto>> SearchAsync(CourseSearchCriteria criteria, CancellationToken cancellationToken = default)
    {
        var courses = await _courseRepository.SearchAsync(criteria, cancellationToken).ConfigureAwait(false);
        return courses.Select(CourseMapper.ToDto).ToList();
    }

    public Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
        => _courseRepository.GetDashboardSummaryAsync(cancellationToken);
}
