// File: App/Services/WpfUserMessageService.cs
// Purpose: WPF implementation of user-facing messages.
// Date: 2026-07-03

using System.Windows;
using Sasd.TrainingControl.Application.Abstractions;

namespace Sasd.TrainingControl.App.Services;

public sealed class WpfUserMessageService : IUserMessageService
{
    public void ShowInfo(string message)
    {
        MessageBox.Show(message, "SASD-Training-Control", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public void ShowWarning(string message)
    {
        MessageBox.Show(message, "SASD-Training-Control", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    public void ShowError(string message)
    {
        MessageBox.Show(message, "SASD-Training-Control", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
