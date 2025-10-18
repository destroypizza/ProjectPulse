using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ProjectPulse.UI.ViewModels;

namespace ProjectPulse.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
