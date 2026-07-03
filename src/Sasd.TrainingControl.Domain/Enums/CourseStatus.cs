// File: Domain/Enums/CourseStatus.cs
// Purpose: Domain enumeration used by SASD-Training-Control.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Domain.Enums;

public enum CourseStatus
{
    Planned = 0,
    InProgress = 1,
    Paused = 2,
    Completed = 3,
    Abandoned = 4,
    Archived = 5
}
