// File: Domain/Entities/JobApplication.cs
// Purpose: Represents a job application or opportunity that can be connected to training needs.
// Date: 2026-07-03

using Sasd.TrainingControl.Domain.Common;
using Sasd.TrainingControl.Domain.Enums;

namespace Sasd.TrainingControl.Domain.Entities;

public sealed class JobApplication : EntityBase
{
    public JobApplication(string companyName, string roleTitle)
    {
        SetCompanyName(companyName);
        SetRoleTitle(roleTitle);
    }

    public string CompanyName { get; private set; } = string.Empty;
    public string RoleTitle { get; private set; } = string.Empty;
    public string? PostingUrl { get; private set; }
    public JobApplicationStatus Status { get; private set; } = JobApplicationStatus.Interesting;
    public string? SkillGapNotes { get; private set; }

    public void SetCompanyName(string companyName)
    {
        CompanyName = Guard.NotBlank(companyName, nameof(companyName), 200);
        Touch();
    }

    public void SetRoleTitle(string roleTitle)
    {
        RoleTitle = Guard.NotBlank(roleTitle, nameof(roleTitle), 300);
        Touch();
    }

    public void SetPostingUrl(string? postingUrl)
    {
        PostingUrl = Guard.OptionalTrimmed(postingUrl, 1000);
        Touch();
    }

    public void SetStatus(JobApplicationStatus status)
    {
        Status = status;
        Touch();
    }

    public void SetSkillGapNotes(string? skillGapNotes)
    {
        SkillGapNotes = Guard.OptionalTrimmed(skillGapNotes, 8000);
        Touch();
    }
}
