using System;
using System.Windows;
using FixMySims.App.ViewModels;
using FixMySims.Core.Interfaces;
using FixMySims.Core.Services;
using FixMySims.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FixMySims.App;

public partial class App : Application
{
    public new static App Current => (App)Application.Current;
    public IServiceProvider Services { get; private set; } = null!;

    public App()
    {
        try
        {
            Services = ConfigureServices();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error configuring services: {ex.Message}", "Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // Infrastructure
        services.AddSingleton<IFileSystem, SystemFileSystem>();
        services.AddSingleton<IHasher, Sha256Hasher>();
        services.AddLogging(configure => 
        {
            configure.AddDebug();
            configure.AddConsole();
        });

        // Core Services
        services.AddTransient<IModScanner, ModScanner>();
        services.AddTransient<IDuplicateDetector, DuplicateDetector>();
        services.AddTransient<IDepthValidator, DepthValidator>();
        services.AddTransient<ICacheCleaner, CacheCleaner>();

        // ViewModels
        services.AddTransient<MainWindowViewModel>();

        // Views
        services.AddTransient<MainWindow>();

        return services.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error starting application: {ex.Message}\n\n{ex.StackTrace}", "Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }
}
