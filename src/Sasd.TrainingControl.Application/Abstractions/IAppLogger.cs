// File: Application/Abstractions/IAppLogger.cs
// Purpose: Technical logging abstraction; user messages are intentionally separate.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Application.Abstractions;

public interface IAppLogger
{
    void Trace(string message);
    void Debug(string message);
    void Information(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
}
