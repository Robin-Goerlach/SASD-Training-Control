// File: Tests/Application/CourseServiceTests.cs
// Purpose: Application service tests with fake repository.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Abstractions;
using Sasd.TrainingControl.Application.Courses;
using Sasd.TrainingControl.Domain.Entities;
using Sasd.TrainingControl.Domain.Enums;
using Xunit;

namespace Sasd.TrainingControl.Application.Tests;

public sealed class CourseServiceTests
{
    [Fact]
    public async Task CreateCourseAsync_StoresCourse()
    {
        var repository = new FakeCourseRepository();
        var service = new CourseService(repository, new NullLogger());

        var result = await service.CreateCourseAsync(new CreateCourseRequest("Advanced SQL", "O'Reilly"));

        Assert.True(result.IsSuccess);
        Assert.Single(repository.Courses);
        Assert.Equal("Advanced SQL", repository.Courses[0].Title);
    }

    [Fact]
    public async Task SetProgressAsync_UpdatesCourse()
    {
        var repository = new FakeCourseRepository();
        var course = new Course("Linux");
        await repository.AddAsync(course);
        var service = new CourseService(repository, new NullLogger());

        var result = await service.SetProgressAsync(course.Id, 50);

        Assert.True(result.IsSuccess);
        Assert.Equal(50, repository.Courses[0].ProgressPercent);
        Assert.Equal(CourseStatus.InProgress, repository.Courses[0].Status);
    }

    private sealed class FakeCourseRepository : ICourseRepository
    {
        private long _nextId = 1;
        public List<Course> Courses { get; } = new();

        public Task AddAsync(Course course, CancellationToken cancellationToken = default)
        {
            course.AssignIdentity(_nextId++);
            Courses.Add(course);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Course course, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<Course?> GetByIdAsync(long id, CancellationToken cancellationToken = default) => Task.FromResult(Courses.FirstOrDefault(x => x.Id == id));
        public Task<IReadOnlyList<Course>> SearchAsync(CourseSearchCriteria criteria, CancellationToken cancellationToken = default) => Task.FromResult((IReadOnlyList<Course>)Courses);
        public Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new DashboardSummaryDto(Courses.Count, 0, 0, 0, Courses.Sum(x => x.LoggedHours), 0));
    }

    private sealed class NullLogger : IAppLogger
    {
        public void Trace(string message) { }
        public void Debug(string message) { }
        public void Information(string message) { }
        public void Warning(string message) { }
        public void Error(string message, Exception? exception = null) { }
    }
}
