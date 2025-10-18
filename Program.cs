using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ProjectPulse.UI.Views;
using ProjectPulse.Core.Services;
using Microsoft.EntityFrameworkCore;
using ProjectPulse.Core.Data;

namespace ProjectPulse;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Инициализация базы данных
            using var context = new ProjectPulseContext();
            context.Database.EnsureCreated();

            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
