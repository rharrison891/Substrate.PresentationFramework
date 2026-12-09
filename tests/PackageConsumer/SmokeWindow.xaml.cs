using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Substrate.Core;
using Substrate.Core.Overlays;
using Substrate.DependencyInjection;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Themes;
#if DEBUG
using Substrate.DeveloperTools.DependencyInjection;
#endif

namespace PackageConsumer;

public partial class SmokeWindow : SubstrateWindow
{
    private const string FrameworkResources = "/Substrate.PresentationFramework;component/";

    public SmokeWindow(IOverlayService service, IEnumerable<IOverlayable> overlays, IDeveloperConsole? console = null)
        : base(service, overlays, console)
    {
        InitializeComponent();
    }

    [STAThread]
    private static int Main()
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        try
        {
            var services = new ServiceCollection();
            services.AddSubstrate().AddTransient<SmokeWindow>();
#if DEBUG
            services.AddSubstrateDeveloperTools();
#endif
            using var provider = services.BuildServiceProvider(new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });
            using var scope = provider.CreateScope();
            var window = scope.ServiceProvider.GetRequiredService<SmokeWindow>();
            try
            {
                window.Verify();
            }
            finally
            {
                window.Close();
            }
            Require(window.OverlayService.Overlays.Count == 0, "Closed window retained its overlays.");
            Console.WriteLine("Package consumer passed.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
        finally
        {
            app.Shutdown();
        }
    }

    private void Verify()
    {
        var model = new SearchModel { Query = "first" };
        DataContext = model;
        Show();
        Pump();

        Require(Editor.Template?.FindName("PART_ContentHost", Editor) is ScrollViewer,
            "ModernTextBox default style did not resolve.");
        Require(ApplyButton.Template?.FindName("Root", ApplyButton) is Border,
            "The handwritten button style did not win over the generated fallback.");
        Require(NativeEditor.Template?.FindName("EditorBorder", NativeEditor) is Border
            && PackagedTab.Template?.FindName("TabBorder", PackagedTab) is Border,
            "The new editor and tab templates did not resolve from the installed package.");
        Require(Editor.Text == "first", "The initial XAML binding did not resolve.");
        Editor.ClearText();
        Pump();
        Require(model.Query == "" && Editor.GetBindingExpression(TextBox.TextProperty) is not null,
            "Clearing ModernTextBox dropped the text binding.");
        model.Query = "second";
        Pump();
        Require(Editor.Text == "second", "The text binding did not receive the next source update.");

        var descriptor = SearchIcon.Icon ?? throw new InvalidOperationException("Icon markup extension returned no descriptor.");
        var icon = SearchIcon.Template?.FindName("PART_Icon", SearchIcon) as TextBlock;
        Require(icon?.Text == descriptor.Glyph && icon.FontFamily == descriptor.FontFamily,
            "IconBlock did not bind the embedded font and glyph.");
        Require(descriptor.FontFamily.GetTypefaces().Any(face =>
                face.TryGetGlyphTypeface(out var glyphs)
                && glyphs.FontUri.ToString().Contains(FrameworkResources, StringComparison.OrdinalIgnoreCase)
                && glyphs.CharacterToGlyphMap.ContainsKey(descriptor.CodePoint)),
            "The embedded Material Symbols font could not supply the glyph.");
        foreach (var file in new[]
        {
            "MaterialSymbolsOutlined-Regular.ttf",
            "MaterialSymbolsOutlined_48pt-Regular.ttf",
            "MaterialSymbolsOutlined_Filled_48pt-Regular.ttf"
        })
        {
            var resource = Application.GetResourceStream(new Uri(FrameworkResources + "Icons/Fonts/" + file, UriKind.Relative));
            using var stream = resource?.Stream;
            Require(stream is not null && stream.Length > 0, $"Missing embedded font {file}.");
        }

        foreach (var theme in ThemeManager.Themes)
        {
            ThemeManager.Apply(theme);
            Pump();
            var palette = new ResourceDictionary { Source = theme.ResourceDictionaryUri };
            var expected = (SolidColorBrush)palette["Substrate.Brush.Surface"];
            Require(Editor.Background is SolidColorBrush actual && actual.Color == expected.Color,
                $"ModernTextBox did not update with {theme.Name}.");
        }

        var toolsFile = Path.Combine(AppContext.BaseDirectory, "Substrate.DeveloperTools.dll");
        var console = OverlayService.Get<IDeveloperConsole>();
#if DEBUG
        Require(File.Exists(toolsFile) && !CanShowDevConsole && console is SubstrateDockableControl,
            "The Debug consumer did not resolve the optional developer console.");
        SetCurrentValue(CanShowDevConsoleProperty, true);
        ToggleOverlay<IDeveloperConsole>();
        Pump();
        var dock = (SubstrateDockableControl)console!;
        Require(dock.IsVisible && dock.Template?.FindName("PART_Move", dock) is not null,
            "The developer console did not show with its packaged template.");
#else
        Require(!File.Exists(toolsFile) && !CanShowDevConsole && console is null,
            "DeveloperTools reached a Release consumer without a package reference.");
#endif
    }

    private static void Pump() =>
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private sealed class SearchModel : SubstrateObject
    {
        public string Query { get => Get<string>(); set => Set(value); }
    }
}
