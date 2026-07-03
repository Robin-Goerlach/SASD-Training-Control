// File: Application/Abstractions/IClock.cs
// Purpose: Time abstraction for testable use cases.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Application.Abstractions;

public interface IClock
{
    DateTime UtcNow { get; }
    DateOnly Today { get; }
}
