// File: Domain/Enums/JobApplicationStatus.cs
// Purpose: Domain enumeration used by SASD-Training-Control.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Domain.Enums;

public enum JobApplicationStatus
{
    Interesting = 0,
    Planned = 1,
    Applied = 2,
    Interview = 3,
    Offer = 4,
    Rejected = 5,
    Archived = 6
}
