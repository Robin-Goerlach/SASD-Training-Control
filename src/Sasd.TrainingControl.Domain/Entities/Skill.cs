// File: Domain/Entities/Skill.cs
// Purpose: Represents a skill or technology that can be linked to courses, projects and applications.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class Skill : EntityBase
{
    public Skill(string name)
    {
        SetName(name);
    }

    public string Name { get; private set; } = string.Empty;
    public string? Category { get; private set; }
    public SkillLevel Level { get; private set; } = SkillLevel.Beginner;
    public string? Notes { get; private set; }

    public void SetName(string name)
    {
        Name = Guard.NotBlank(name, nameof(name), 200);
        Touch();
    }

    public void SetCategory(string? category)
    {
        Category = Guard.OptionalTrimmed(category, 200);
        Touch();
    }

    public void SetLevel(SkillLevel level)
    {
        Level = level;
        Touch();
    }

    public void SetNotes(string? notes)
    {
        Notes = Guard.OptionalTrimmed(notes, 4000);
        Touch();
    }
}
