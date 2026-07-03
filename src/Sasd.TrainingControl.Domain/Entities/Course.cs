// File: Domain/Entities/Course.cs
// Purpose: Represents a managed training course in SASD-Training-Control.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class Course : EntityBase
{
    public Course(string title)
    {
        SetTitle(title);
    }

    public string Title { get; private set; } = string.Empty;
    public long? ProviderId { get; private set; }
    public string? ProviderNameSnapshot { get; private set; }
    public string? MainUrl { get; private set; }
    public string? Description { get; private set; }
    public string? Category { get; private set; }
    public CourseStatus Status { get; private set; } = CourseStatus.Planned;
    public Priority Priority { get; private set; } = Priority.Medium;
    public int ProgressPercent { get; private set; }
    public double? EstimatedHours { get; private set; }
    public double LoggedHours { get; private set; }
    public DateOnly? StartDate { get; private set; }
    public DateOnly? CompletedDate { get; private set; }
    public string? InternalComment { get; private set; }

    public static Course Rehydrate(
        long id,
        string title,
        long? providerId,
        string? providerNameSnapshot,
        string? mainUrl,
        string? description,
        string? category,
        CourseStatus status,
        Priority priority,
        int progressPercent,
        double? estimatedHours,
        double loggedHours,
        DateOnly? startDate,
        DateOnly? completedDate,
        string? internalComment,
        DateTime createdAtUtc,
        DateTime updatedAtUtc)
    {
        var course = new Course(title)
        {
            ProviderId = providerId,
            ProviderNameSnapshot = providerNameSnapshot,
            MainUrl = mainUrl,
            Description = description,
            Category = category,
            Status = status,
            Priority = priority,
            ProgressPercent = progressPercent,
            EstimatedHours = estimatedHours,
            LoggedHours = loggedHours,
            StartDate = startDate,
            CompletedDate = completedDate,
            InternalComment = internalComment
        };

        course.RestoreIdentity(id, createdAtUtc, updatedAtUtc);
        return course;
    }

    public void SetTitle(string title)
    {
        Title = Guard.NotBlank(title, nameof(title), 400);
        Touch();
    }

    public void SetProvider(long? providerId, string? providerNameSnapshot = null)
    {
        if (providerId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(providerId), "Provider identity must be positive when set.");
        }

        ProviderId = providerId;
        ProviderNameSnapshot = Guard.OptionalTrimmed(providerNameSnapshot, 200);
        Touch();
    }

    public void SetMainUrl(string? mainUrl)
    {
        MainUrl = Guard.OptionalTrimmed(mainUrl, 1000);
        Touch();
    }

    public void SetDescription(string? description)
    {
        Description = Guard.OptionalTrimmed(description, 8000);
        Touch();
    }

    public void SetCategory(string? category)
    {
        Category = Guard.OptionalTrimmed(category, 200);
        Touch();
    }

    public void SetPriority(Priority priority)
    {
        Priority = priority;
        Touch();
    }

    public void SetStatus(CourseStatus status)
    {
        Status = status;
        if (status == CourseStatus.Completed)
        {
            ProgressPercent = 100;
            CompletedDate ??= DateOnly.FromDateTime(DateTime.UtcNow);
        }

        if (status == CourseStatus.InProgress)
        {
            StartDate ??= DateOnly.FromDateTime(DateTime.UtcNow);
        }

        Touch();
    }

    public void SetProgress(int progressPercent)
    {
        ProgressPercent = Guard.Percent(progressPercent, nameof(progressPercent));
        if (ProgressPercent == 100)
        {
            Status = CourseStatus.Completed;
            CompletedDate ??= DateOnly.FromDateTime(DateTime.UtcNow);
        }
        else if (ProgressPercent > 0 && Status == CourseStatus.Planned)
        {
            Status = CourseStatus.InProgress;
            StartDate ??= DateOnly.FromDateTime(DateTime.UtcNow);
        }

        Touch();
    }

    public void SetEstimatedHours(double? estimatedHours)
    {
        EstimatedHours = estimatedHours is null ? null : Guard.NonNegative(estimatedHours.Value, nameof(estimatedHours));
        Touch();
    }

    public void AddLoggedHours(double hours)
    {
        LoggedHours += Guard.NonNegative(hours, nameof(hours));
        Touch();
    }

    public void SetDates(DateOnly? startDate, DateOnly? completedDate)
    {
        if (startDate is not null && completedDate is not null && completedDate < startDate)
        {
            throw new ArgumentException("Completed date must not be before start date.");
        }

        StartDate = startDate;
        CompletedDate = completedDate;
        Touch();
    }

    public void SetInternalComment(string? internalComment)
    {
        InternalComment = Guard.OptionalTrimmed(internalComment, 8000);
        Touch();
    }
}
