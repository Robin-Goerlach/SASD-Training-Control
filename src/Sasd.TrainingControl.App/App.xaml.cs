// File: App/App.xaml.cs
// Purpose: WPF application startup and bootstrap hook.
// Date: 2026-07-03

using System.Windows;

namespace Sasd.TrainingControl.App;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            var bootstrapper = new AppBootstrapper();
            var window = await bootstrapper.CreateMainWindowAsync().ConfigureAwait(true);
            window.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "SASD-Training-Control could not be started.\n\n" + ex.Message,
                "Startup error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }
}
