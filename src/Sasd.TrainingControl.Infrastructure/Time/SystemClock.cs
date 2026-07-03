// File: Infrastructure/Time/SystemClock.cs
// Purpose: Production clock implementation.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Abstractions;

namespace Sasd.TrainingControl.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Now);
}
