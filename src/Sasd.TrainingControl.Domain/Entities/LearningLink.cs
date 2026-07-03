// File: Domain/Entities/LearningLink.cs
// Purpose: Represents a curated learning URL with comments and optional course/project/application relation.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class LearningLink : EntityBase
{
    public LearningLink(string title, string url)
    {
        SetTitle(title);
        SetUrl(url);
    }

    public long? CourseId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public LinkKind Kind { get; private set; } = LinkKind.Other;
    public string? Comment { get; private set; }
    public string? Tags { get; private set; }
    public bool IsArchived { get; private set; }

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

    public void SetUrl(string url)
    {
        Url = Guard.NotBlank(url, nameof(url), 1000);
        Touch();
    }

    public void SetKind(LinkKind kind)
    {
        Kind = kind;
        Touch();
    }

    public void SetComment(string? comment)
    {
        Comment = Guard.OptionalTrimmed(comment, 8000);
        Touch();
    }

    public void SetTags(string? tags)
    {
        Tags = Guard.OptionalTrimmed(tags, 1000);
        Touch();
    }

    public void Archive()
    {
        IsArchived = true;
        Touch();
    }
}
