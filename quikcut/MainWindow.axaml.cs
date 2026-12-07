using Avalonia.Controls;
using quikcut.ViewModels;

namespace quikcut;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}