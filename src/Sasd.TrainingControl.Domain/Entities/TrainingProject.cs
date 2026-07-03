// File: Domain/Entities/TrainingProject.cs
// Purpose: Represents a SASD project that can be supported by courses and skills.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class TrainingProject : EntityBase
{
    public TrainingProject(string name)
    {
        SetName(name);
    }

    public string Name { get; private set; } = string.Empty;
    public string? RepositoryUrl { get; private set; }
    public string? Notes { get; private set; }

    public void SetName(string name)
    {
        Name = Guard.NotBlank(name, nameof(name), 200);
        Touch();
    }

    public void SetRepositoryUrl(string? repositoryUrl)
    {
        RepositoryUrl = Guard.OptionalTrimmed(repositoryUrl, 1000);
        Touch();
    }

    public void SetNotes(string? notes)
    {
        Notes = Guard.OptionalTrimmed(notes, 8000);
        Touch();
    }
}
