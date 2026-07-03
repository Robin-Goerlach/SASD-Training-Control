// File: Application/Abstractions/IApplicationDatabaseInitializer.cs
// Purpose: Initializes or migrates the local application database.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Application.Abstractions;

public interface IApplicationDatabaseInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
