// File: Application/Abstractions/IBackupService.cs
// Purpose: Creates restore-oriented backups of local data and attachments.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Application.Abstractions;

public interface IBackupService
{
    Task<string> CreateManualBackupAsync(CancellationToken cancellationToken = default);
}
