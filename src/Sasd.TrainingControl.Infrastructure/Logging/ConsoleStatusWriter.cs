// File: Infrastructure/Logging/ConsoleStatusWriter.cs
// Purpose: Standardized console output for CLI tools and scripts.
// Date: 2026-07-03

using Sasd.TrainingControl.Application.Abstractions;

namespace Sasd.TrainingControl.Infrastructure.Logging;

public sealed class ConsoleStatusWriter : IConsoleStatusWriter
{
    public void Info(string source, string message) => Write("INF", source, message);
    public void Warning(string source, string message) => Write("WRN", source, message);
    public void Error(string source, string message) => Write("ERR", source, message);

    private static void Write(string level, string source, string message)
    {
        Console.WriteLine($"[{DateTime.UtcNow:O}] [{level}] [{source}] {LogRedactor.Redact(message)}");
    }
}
