// File: Domain/Enums/LearningTaskStatus.cs
// Purpose: Domain enumeration used by SASD-Training-Control.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Domain.Enums;

public enum LearningTaskStatus
{
    Open = 0,
    InProgress = 1,
    Done = 2,
    Cancelled = 3
}
