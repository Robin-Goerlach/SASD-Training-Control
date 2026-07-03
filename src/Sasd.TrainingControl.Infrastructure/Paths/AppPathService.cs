// File: Infrastructure/Paths/AppPathService.cs
// Purpose: Implements the SASD-GmbH local AppData path standard.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Abstractions;

namespace Sasd.TrainingControl.Infrastructure.Paths;

public sealed class AppPathService : IAppPathService
{
    public const string CompanyFolderName = "SASD-GmbH";
    public const string ProductFolderName = "SASD-Training-Control";
    public const string DatabaseFileName = "training-control.db";

    public AppPathService(string? baseDirectoryOverride = null)
    {
        BaseDirectory = baseDirectoryOverride ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            CompanyFolderName,
            ProductFolderName);
    }

    public string BaseDirectory { get; }
    public string DataDirectory => Path.Combine(BaseDirectory, "data");
    public string ConfigDirectory => Path.Combine(BaseDirectory, "config");
    public string AttachmentDirectory => Path.Combine(BaseDirectory, "attachments");
    public string ExportDirectory => Path.Combine(BaseDirectory, "exports");
    public string BackupDirectory => Path.Combine(BaseDirectory, "backups");
    public string LogDirectory => Path.Combine(BaseDirectory, "logs");
    public string CacheDirectory => Path.Combine(BaseDirectory, "cache");
    public string DatabasePath => Path.Combine(DataDirectory, DatabaseFileName);

    public void EnsureDirectories()
    {
        Directory.CreateDirectory(BaseDirectory);
        Directory.CreateDirectory(DataDirectory);
        Directory.CreateDirectory(ConfigDirectory);
        Directory.CreateDirectory(AttachmentDirectory);
        Directory.CreateDirectory(Path.Combine(AttachmentDirectory, "certificates"));
        Directory.CreateDirectory(Path.Combine(AttachmentDirectory, "course-material"));
        Directory.CreateDirectory(Path.Combine(AttachmentDirectory, "screenshots"));
        Directory.CreateDirectory(Path.Combine(AttachmentDirectory, "other"));
        Directory.CreateDirectory(ExportDirectory);
        Directory.CreateDirectory(Path.Combine(ExportDirectory, "markdown"));
        Directory.CreateDirectory(Path.Combine(ExportDirectory, "csv"));
        Directory.CreateDirectory(Path.Combine(ExportDirectory, "json"));
        Directory.CreateDirectory(Path.Combine(ExportDirectory, "pdf"));
        Directory.CreateDirectory(BackupDirectory);
        Directory.CreateDirectory(Path.Combine(BackupDirectory, "manual"));
        Directory.CreateDirectory(Path.Combine(BackupDirectory, "automatic"));
        Directory.CreateDirectory(LogDirectory);
        Directory.CreateDirectory(CacheDirectory);
    }
}
