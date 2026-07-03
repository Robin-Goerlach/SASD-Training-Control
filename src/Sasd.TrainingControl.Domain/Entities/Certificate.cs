// File: Domain/Entities/Certificate.cs
// Purpose: Represents a certificate or proof document for a completed course.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class Certificate : EntityBase
{
    public Certificate(string title, string relativeFilePath)
    {
        SetTitle(title);
        SetRelativeFilePath(relativeFilePath);
    }

    public long? CourseId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string RelativeFilePath { get; private set; } = string.Empty;
    public DateOnly? IssuedDate { get; private set; }
    public string? Notes { get; private set; }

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

    public void SetRelativeFilePath(string relativeFilePath)
    {
        RelativeFilePath = Guard.NotBlank(relativeFilePath, nameof(relativeFilePath), 1000);
        Touch();
    }

    public void SetIssuedDate(DateOnly? issuedDate)
    {
        IssuedDate = issuedDate;
        Touch();
    }

    public void SetNotes(string? notes)
    {
        Notes = Guard.OptionalTrimmed(notes, 8000);
        Touch();
    }
}
