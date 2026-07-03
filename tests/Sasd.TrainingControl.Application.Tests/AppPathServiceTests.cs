// File: Tests/Application/AppPathServiceTests.cs
// Purpose: Verifies the SASD-GmbH AppData path standard.
// Date: 2026-07-03

using Sasd.TrainingControl.Infrastructure.Paths;
using Xunit;

namespace Sasd.TrainingControl.Application.Tests;

public sealed class AppPathServiceTests
{
    [Fact]
    public void Constants_match_storage_standard()
    {
        Assert.Equal("SASD-GmbH", AppPathService.CompanyFolderName);
        Assert.Equal("SASD-Training-Control", AppPathService.ProductFolderName);
        Assert.Equal("training-control.db", AppPathService.DatabaseFileName);
    }

    [Fact]
    public void EnsureDirectories_creates_expected_layout()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "SASD-Training-Control-Test", Guid.NewGuid().ToString("N"));
        var service = new AppPathService(tempRoot);

        service.EnsureDirectories();

        Assert.True(Directory.Exists(service.DataDirectory));
        Assert.True(Directory.Exists(service.ConfigDirectory));
        Assert.True(Directory.Exists(service.AttachmentDirectory));
        Assert.True(Directory.Exists(service.ExportDirectory));
        Assert.True(Directory.Exists(service.BackupDirectory));
        Assert.True(Directory.Exists(service.LogDirectory));

        Directory.Delete(tempRoot, recursive: true);
    }
}
