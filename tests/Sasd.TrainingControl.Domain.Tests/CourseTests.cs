// File: Tests/Domain/CourseTests.cs
// Purpose: Domain tests for Course validation and status changes.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Entities;
using Sasd.TrainingControl.Domain.Enums;
using Xunit;

namespace Sasd.TrainingControl.Domain.Tests;

public sealed class CourseTests
{
    [Fact]
    public void Constructor_RejectsEmptyTitle()
    {
        Assert.Throws<ArgumentException>(() => new Course("   "));
    }

    [Fact]
    public void SetProgress_RejectsInvalidPercent()
    {
        var course = new Course("Linux Performance Monitoring");
        Assert.Throws<ArgumentOutOfRangeException>(() => course.SetProgress(101));
    }

    [Fact]
    public void SetProgress_OneHundredMarksCompleted()
    {
        var course = new Course("Linux Performance Monitoring");
        course.SetProgress(100);
        Assert.Equal(CourseStatus.Completed, course.Status);
        Assert.NotNull(course.CompletedDate);
    }

    [Fact]
    public void AddLoggedHours_RejectsNegativeValue()
    {
        var course = new Course("C# Advanced");
        Assert.Throws<ArgumentOutOfRangeException>(() => course.AddLoggedHours(-1));
    }
}
