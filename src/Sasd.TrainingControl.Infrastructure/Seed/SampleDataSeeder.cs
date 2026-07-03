// File: Infrastructure/Seed/SampleDataSeeder.cs
// Purpose: Adds first demo courses when the database is empty.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Courses;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Infrastructure.Seed;

public sealed class SampleDataSeeder
{
    private readonly CourseService _courseService;

    public SampleDataSeeder(CourseService courseService)
    {
        _courseService = courseService;
    }

    public async Task SeedIfEmptyAsync(CancellationToken cancellationToken = default)
    {
        var current = await _courseService.SearchAsync(new CourseSearchCriteria(MaxResults: 1), cancellationToken).ConfigureAwait(false);
        if (current.Count > 0)
        {
            return;
        }

        await _courseService.CreateCourseAsync(new CreateCourseRequest(
            "Linux Performance Monitoring",
            "O'Reilly",
            "https://learning.oreilly.com/",
            "Job Application",
            "perf, ftrace, strace, eBPF and diagnostic workflow.",
            Priority.High,
            12,
            "Useful for Linux Engineer interviews."), cancellationToken).ConfigureAwait(false);

        await _courseService.CreateCourseAsync(new CreateCourseRequest(
            "C# 12 and .NET 8 Advanced Topics",
            "LinkedIn Learning",
            "https://www.linkedin.com/learning/",
            "SASD Project",
            "Advanced C# language features, async, diagnostics and maintainability.",
            Priority.High,
            10,
            "Useful for WPF and local desktop tooling."), cancellationToken).ConfigureAwait(false);

        await _courseService.CreateCourseAsync(new CreateCourseRequest(
            "Advanced SQL for Developers",
            "O'Reilly",
            "https://learning.oreilly.com/",
            "Database",
            "Indexes, window functions, query plans and data modeling.",
            Priority.Medium,
            8,
            null), cancellationToken).ConfigureAwait(false);
    }
}
