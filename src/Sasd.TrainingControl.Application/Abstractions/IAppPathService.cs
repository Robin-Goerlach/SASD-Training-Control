// File: Application/Abstractions/IAppPathService.cs
// Purpose: Defines the SASD-GmbH local AppData path contract.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Application.Abstractions;

public interface IAppPathService
{
    string BaseDirectory { get; }
    string DataDirectory { get; }
    string ConfigDirectory { get; }
    string AttachmentDirectory { get; }
    string ExportDirectory { get; }
    string BackupDirectory { get; }
    string LogDirectory { get; }
    string CacheDirectory { get; }
    string DatabasePath { get; }
    void EnsureDirectories();
}
