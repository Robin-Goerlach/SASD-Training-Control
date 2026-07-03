// File: App/App.xaml.cs
// Purpose: WPF application startup and bootstrap hook.
// Date: 2026-07-03

using System.Windows;
using WpfApplication = System.Windows.Application;
using WpfMessageBox = System.Windows.MessageBox;

namespace Sasd.TrainingControl.App;

public partial class App : WpfApplication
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
            WpfMessageBox.Show(
                "SASD-Training-Control could not be started.\n\n" + ex.Message,
                "Startup error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }
}
