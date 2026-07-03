// File: Infrastructure/Logging/LogRedactor.cs
// Purpose: Keeps sensitive content out of logs.
// Date: 2026-07-03

using System.Text.RegularExpressions;

namespace Sasd.TrainingControl.Infrastructure.Logging;

public static partial class LogRedactor
{
    public static string Redact(string? message)
    {
        if (string.IsNullOrEmpty(message))
        {
            return string.Empty;
        }

        var redacted = EmailRegex().Replace(message, "[email-redacted]");
        redacted = TokenRegex().Replace(redacted, "$1=[redacted]");
        return redacted;
    }

    [GeneratedRegex("[A-Z0-9._%+-]+@[A-Z0-9.-]+\\.[A-Z]{2,}", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();

    [GeneratedRegex("(password|token|secret|apiKey|api_key)\\s*=\\s*[^;\\s]+", RegexOptions.IgnoreCase)]
    private static partial Regex TokenRegex();
}
