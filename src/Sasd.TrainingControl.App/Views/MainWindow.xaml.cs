// File: App/Views/MainWindow.xaml.cs
// Purpose: Main WPF window for SASD-Training-Control.
// Date: 2026-07-03

using Sasd.TrainingControl.App.ViewModels;
using WpfWindow = System.Windows.Window;

namespace Sasd.TrainingControl.App.Views;

public partial class MainWindow : WpfWindow
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
