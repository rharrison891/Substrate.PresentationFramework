using Microsoft.Extensions.DependencyInjection;
using Substrate.DependencyInjection;
using Substrate.PresentationFramework.Themes;
using System.Windows;
#if DEBUG
using Microsoft.Extensions.Logging;
using Substrate.DeveloperTools.DependencyInjection;
using Substrate.TestApplication.DeveloperTools;
#endif

namespace Substrate.TestApplication;

public partial class App : Application
{
    private ServiceProvider? _provider;
    private IServiceScope? _windowScope;

    public static IServiceProvider Services { get; private set; } = null!;

    #region Application Lifecycle

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();

        services.AddSubstrate();

#if DEBUG
        services.AddSubstrateDeveloperTools()
            .AddSubstrateLogTool()
            .AddDeveloperTool<ApplicationInfoProvider>();
#endif

        services.AddTransient<DevConsoleTestWindow>();

        _provider = services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });

        Services = _provider;
#if DEBUG
        Services.GetRequiredService<ILogger<App>>().LogInformation("Test application started.");
#endif

        ThemeManager.Initialize(Theme.Dark);

        base.OnStartup(e);

        _windowScope = _provider.CreateScope();

        MainWindow = _windowScope.ServiceProvider
            .GetRequiredService<DevConsoleTestWindow>();

        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _windowScope?.Dispose();
        _provider?.Dispose();

        base.OnExit(e);
    }

    #endregion
}
