// File: Domain/Entities/LearningTask.cs
// Purpose: Represents a learning task with priority and due date.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class LearningTask : EntityBase
{
    public LearningTask(string title)
    {
        SetTitle(title);
    }

    public long? CourseId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Notes { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public Priority Priority { get; private set; } = Priority.Medium;
    public LearningTaskStatus Status { get; private set; } = LearningTaskStatus.Open;

    public void SetCourse(long? courseId)
    {
        if (courseId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(courseId), "Course identity must be positive when set.");
        }

        CourseId = courseId;
        Touch();
    }

    public void SetTitle(string title)
    {
        Title = Guard.NotBlank(title, nameof(title), 400);
        Touch();
    }

    public void SetNotes(string? notes)
    {
        Notes = Guard.OptionalTrimmed(notes, 8000);
        Touch();
    }

    public void SetDueDate(DateOnly? dueDate)
    {
        DueDate = dueDate;
        Touch();
    }

    public void SetPriority(Priority priority)
    {
        Priority = priority;
        Touch();
    }

    public void MarkDone()
    {
        Status = LearningTaskStatus.Done;
        Touch();
    }
}
