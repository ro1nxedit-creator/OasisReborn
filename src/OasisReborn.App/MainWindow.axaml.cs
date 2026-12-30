using Avalonia.Controls;
using OasisReborn.App.ViewModels;

namespace OasisReborn.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
