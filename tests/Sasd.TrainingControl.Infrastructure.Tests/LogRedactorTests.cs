// File: Tests/Infrastructure/LogRedactorTests.cs
// Purpose: Ensures sensitive data is not written plainly to logs.
// Date: 2026-07-03

using Sasd.TrainingControl.Infrastructure.Logging;
using Xunit;

namespace Sasd.TrainingControl.Infrastructure.Tests;

public sealed class LogRedactorTests
{
    [Fact]
    public void Redact_RemovesEmailAndTokenValues()
    {
        var result = LogRedactor.Redact("user robin@example.com token=abc123");

        Assert.DoesNotContain("robin@example.com", result);
        Assert.DoesNotContain("abc123", result);
        Assert.Contains("[email-redacted]", result);
        Assert.Contains("token=[redacted]", result);
    }
}
