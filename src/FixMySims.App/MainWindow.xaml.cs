using System.Windows;
using FixMySims.App.ViewModels;

namespace FixMySims.App;

public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
