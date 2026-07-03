// File: Application/Abstractions/IConsoleStatusWriter.cs
// Purpose: Standardized CLI/console output abstraction.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Application.Abstractions;

public interface IConsoleStatusWriter
{
    void Info(string source, string message);
    void Warning(string source, string message);
    void Error(string source, string message);
}
