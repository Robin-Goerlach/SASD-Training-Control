// File: Infrastructure/Logging/FileAppLogger.cs
// Purpose: Minimal file logger with SASD-style severity output and redaction.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Abstractions;

namespace Sasd.TrainingControl.Infrastructure.Logging;

public sealed class FileAppLogger : IAppLogger
{
    private readonly IAppPathService _paths;
    private readonly object _sync = new();

    public FileAppLogger(IAppPathService paths)
    {
        _paths = paths;
    }

    public void Trace(string message) => Write("TRC", message, null);
    public void Debug(string message) => Write("DBG", message, null);
    public void Information(string message) => Write("INF", message, null);
    public void Warning(string message) => Write("WRN", message, null);
    public void Error(string message, Exception? exception = null) => Write("ERR", message, exception);

    private void Write(string level, string message, Exception? exception)
    {
        Directory.CreateDirectory(_paths.LogDirectory);
        var file = Path.Combine(_paths.LogDirectory, $"training-control-{DateTime.UtcNow:yyyy-MM-dd}.log");
        var safeMessage = LogRedactor.Redact(message);
        var line = $"[{DateTime.UtcNow:O}] [{level}] {safeMessage}";
        if (exception is not null)
        {
            line += $" | {exception.GetType().Name}: {LogRedactor.Redact(exception.Message)}";
        }

        lock (_sync)
        {
            File.AppendAllText(file, line + Environment.NewLine);
        }
    }
}
