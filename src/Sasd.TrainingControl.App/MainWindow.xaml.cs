// File: App/MainWindow.xaml.cs
// Purpose: Main WPF window for SASD-Training-Control.
// Date: 2026-07-03

using System.Windows;
using Sasd.TrainingControl.App.ViewModels;

namespace Sasd.TrainingControl.App;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
