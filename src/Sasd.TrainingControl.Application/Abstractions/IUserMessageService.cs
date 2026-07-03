// File: Application/Abstractions/IUserMessageService.cs
// Purpose: User-visible message abstraction separated from technical logging.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Application.Abstractions;

public interface IUserMessageService
{
    void ShowInfo(string message);
    void ShowWarning(string message);
    void ShowError(string message);
}
