// File: Domain/Entities/LearningNote.cs
// Purpose: Represents a learning note, summary or comment belonging to a course or topic.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class LearningNote : EntityBase
{
    public LearningNote(string title, string markdown)
    {
        SetTitle(title);
        SetMarkdown(markdown);
    }

    public long? CourseId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Markdown { get; private set; } = string.Empty;
    public NoteVisibility Visibility { get; private set; } = NoteVisibility.Private;
    public string? Tags { get; private set; }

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

    public void SetMarkdown(string markdown)
    {
        Markdown = Guard.NotBlank(markdown, nameof(markdown), 50000);
        Touch();
    }

    public void SetVisibility(NoteVisibility visibility)
    {
        Visibility = visibility;
        Touch();
    }

    public void SetTags(string? tags)
    {
        Tags = Guard.OptionalTrimmed(tags, 1000);
        Touch();
    }
}
