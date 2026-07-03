// File: Tests/Infrastructure/AppPathServiceTests.cs
// Purpose: Tests for the SASD-GmbH path standard.
// Date: 2026-07-03

using Sasd.TrainingControl.Infrastructure.Paths;
using Xunit;

namespace Sasd.TrainingControl.Infrastructure.Tests;

public sealed class AppPathServiceTests
{
    [Fact]
    public void Constructor_UsesSasdGmbhProductPath()
    {
        var service = new AppPathService(baseDirectoryOverride: Path.Combine("X:", "SASD-GmbH", "SASD-Training-Control"));

        Assert.Contains("SASD-GmbH", service.BaseDirectory);
        Assert.Contains("SASD-Training-Control", service.BaseDirectory);
        Assert.EndsWith(Path.Combine("data", "training-control.db"), service.DatabasePath);
    }

    [Fact]
    public void EnsureDirectories_CreatesExpectedLayout()
    {
        var temp = Path.Combine(Path.GetTempPath(), "SASD-Training-Control-Tests", Guid.NewGuid().ToString("N"));
        try
        {
            var service = new AppPathService(temp);
            service.EnsureDirectories();
            Assert.True(Directory.Exists(service.DataDirectory));
            Assert.True(Directory.Exists(Path.Combine(service.AttachmentDirectory, "certificates")));
            Assert.True(Directory.Exists(Path.Combine(service.BackupDirectory, "manual")));
            Assert.True(Directory.Exists(service.LogDirectory));
        }
        finally
        {
            if (Directory.Exists(temp))
            {
                Directory.Delete(temp, recursive: true);
            }
        }
    }
}
