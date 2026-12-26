using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Substrate.Core;
using Substrate.Core.Overlays;
using Substrate.Core.Services;
using Substrate.DependencyInjection;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Themes;
#if DEBUG
using Substrate.DeveloperTools.DependencyInjection;
using Substrate.DeveloperTools.ViewModels;
#endif

namespace PackageConsumer;

public partial class SmokeWindow : SubstrateWindow
{
    private const string FrameworkResources = "/Substrate.PresentationFramework;component/";

    public SmokeWindow() => InitializeComponent();

    public SmokeWindow(IOverlayService service, IEnumerable<IOverlayable> overlays, SearchModel model, IDeveloperConsole? console = null)
        : base(service, overlays, console)
    {
        InitializeComponent();
        DataContext = model;
    }

    [STAThread]
    private static int Main()
    {
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        try
        {
            ThemeManager.Initialize();
            Require(ThemeManager.CurrentTheme == Theme.Default, "Unexpected startup palette.");
            var services = new ServiceCollection();
            services.AddSubstrate().AddScoped<SearchModel>().AddTransient<SmokeWindow>();
            services.AddSingleton<DetailsModel>();
#if DEBUG
            services.AddSubstrateDeveloperTools().AddDeveloperTool<StatusTool>().AddDeveloperTool<StatusTool>();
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
                window.Verify(scope.ServiceProvider.GetRequiredService<SearchModel>(),
                    scope.ServiceProvider.GetRequiredService<DetailsModel>());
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

    private void Verify(SearchModel model, DetailsModel destination)
    {
        Require(DataContext == model, "Window lost its scope's model.");
        model.Query = "first";
        Show();
        Pump();

        CheckResults("No results");
        model.Items.Add("First");
        CheckResults("Results available");
        model.Items.RemoveAt(0);
        CheckResults("No results");

        void CheckResults(string expected)
        {
            Pump();
            var content = (ContentPresenter)Results.Template.FindName("Presenter", Results);
            Require(VisualTreeHelper.GetChild(content, 0) is TextBlock label && label.Text == expected,
                $"Computed collection binding did not display '{expected}'.");
        }

        Master.SelectedIndex = 1;
        Pump();
        Require(Detail.Text == "Grace" && Detail.DataContext == model.Customers[1], "Wrong master-detail context.");
        Require(Initial.Text == "G" && Caption.Text == "[G]" && SecondCaption.Text == "[G]",
            "Initial computed bindings did not resolve.");
        Detail.SelectAll();
        Detail.SelectedText = "Edited";
        Pump();
        Require(model.SelectedCustomer?.FirstName == "Edited", "Native editor did not write to the selected customer.");
        Require(Initial.Text == "E" && Caption.Text == "[E]" && SecondCaption.Text == "[E]",
            "Direct or transitive computed bindings did not refresh.");
        var peer = new System.Windows.Automation.Peers.ButtonAutomationPeer(ApplyButton);
        ((System.Windows.Automation.Provider.IInvokeProvider)peer).Invoke();
        Pump();
        Require(model.AppliedName == "Edited", "Native command was not executed.");
        Master.SelectedIndex = 0;
        Pump();
        Require(Detail.Text == "Ada", "Changing selection did not refresh the detail.");
        var navigation = model.Navigation.NavigateToAsync<DetailsModel>();
        Require(navigation.IsCompletedSuccessfully && navigation.Result, "Non-animated navigation failed.");
        Pump();
        var presenter = (ContentPresenter)Host.Template.FindName("PART_Presenter", Host);
        Require(Host.Content == destination && Host.DataContext == model &&
            VisualTreeHelper.GetChild(presenter, 0) is TextBlock { Text: "Details" },
            "The window's implicit template or DI destination did not resolve.");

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
        var tools = (DeveloperConsoleViewModel)dock.DataContext;
        Require(tools.Entries.Count == 1 && tools.CurrentView is TextBlock { Text: "second" }, "Provider discovery failed.");
        var view = tools.CurrentView;
        model.Query = "updated";
        Pump();
        Require(view is TextBlock { Text: "updated" }, "The tool did not refresh its scoped data.");
        tools.SearchText = "no match";
        Require(tools.CurrentView == null, "Filtering retained an unmatched provider.");
        tools.SearchText = "status";
        ToggleOverlay<IDeveloperConsole>();
        Pump();
        ToggleOverlay<IDeveloperConsole>();
        Pump();
        Require(dock.IsVisible && tools.CurrentView == view, "Reopening recreated the tool.");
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

}

public sealed class SearchModel(INavigationService navigation) : SubstrateObject
{
    public ObservableCollection<string> Items { get; } = [];
    public static readonly ComputedProperty HasItemsProperty =
        ObservableProperty.RegisterComputed<SearchModel>([nameof(Items)]);
    public bool HasItems => Items.Count > 0;

    public INavigationService Navigation { get; } = navigation;
    public string Query { get => Get<string>() ?? ""; set => Set(value); }
    public Customer[] Customers { get; } = [new() { FirstName = "Ada" }, new() { FirstName = "Grace" }];
    public Customer? SelectedCustomer { get => Get<Customer?>(); set => Set(value); }
    public string? AppliedName { get; private set; }
    private SubstrateCommand? _apply;
    public SubstrateCommand Apply => _apply ??= new SubstrateCommand(() => AppliedName = SelectedCustomer?.FirstName);
}

public sealed class Customer : SubstrateObject
{
    public string FirstName { get => Get<string>() ?? ""; set => Set(value); }

    public static readonly ComputedProperty InitialProperty =
        ObservableProperty.RegisterComputed<Customer>([nameof(FirstName)]);
    public string Initial => FirstName.Length == 0 ? "" : FirstName[..1];

    public static readonly ComputedProperty CaptionProperty =
        ObservableProperty.RegisterComputed<Customer>([nameof(Initial)]);
    public string Caption => $"[{Initial}]";
}

public sealed class DetailsModel : SubstrateViewModel
{
    public string Heading => "Details";
}

#if DEBUG
public sealed class StatusTool(SearchModel model) : DeveloperToolProvider
{
    public override string Name => "Status";
    public override FrameworkElement CreateView()
    {
        var text = new TextBlock();
        text.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding(nameof(SearchModel.Query)) { Source = model });
        return text;
    }
}
#endif
