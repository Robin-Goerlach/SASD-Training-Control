// File: Domain/Entities/Provider.cs
// Purpose: Represents a training provider such as O'Reilly, LinkedIn Learning or Udemy.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class Provider : EntityBase
{
    public Provider(string name)
    {
        SetName(name);
    }

    public string Name { get; private set; } = string.Empty;
    public string? WebsiteUrl { get; private set; }
    public string? Notes { get; private set; }

    public void SetName(string name)
    {
        Name = Guard.NotBlank(name, nameof(name), 200);
        Touch();
    }

    public void SetWebsiteUrl(string? websiteUrl)
    {
        WebsiteUrl = Guard.OptionalTrimmed(websiteUrl, 1000);
        Touch();
    }

    public void SetNotes(string? notes)
    {
        Notes = Guard.OptionalTrimmed(notes, 4000);
        Touch();
    }
}
