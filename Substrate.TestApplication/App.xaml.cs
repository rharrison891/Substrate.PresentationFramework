using System.Windows;
using Substrate.PresentationFramework.Themes;

namespace Substrate.TestApplication;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        ThemeManager.Initialize(Theme.Dark);
        base.OnStartup(e);
    }
}
