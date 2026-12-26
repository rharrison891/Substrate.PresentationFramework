# Using Substrate in WPF

Target `net10.0-windows` with `<UseWPF>true</UseWPF>` and reference
`Substrate.PresentationFramework`. Add `Substrate.DependencyInjection` for
Microsoft DI integration. The controls use the public XAML namespace
`https://substrate.dev/wpf`. Resource dictionaries inside PresentationFramework
use CLR namespace declarations when referring to framework types.

## Content and data contexts

`SubstrateLabelledContent` is a ContentControl. A child editor inherits
the surrounding data context. A local assignment on a descendant affects
its subtree. A data template sees its item, while an element passed as
content retains normal WPF inheritance. For example, selecting another
customer updates both the native editor and the Substrate editor below.

```xml
<s:SubstrateLabelledContent Label="Customer">
    <StackPanel DataContext="{Binding SelectedCustomer}">
        <TextBox Text="{Binding FirstName, UpdateSourceTrigger=PropertyChanged}" />
        <s:SubstrateModernTextBox Text="{Binding Email}" />
    </StackPanel>
</s:SubstrateLabelledContent>
```

Use `INotifyPropertyChanged` for replacements and edits. Inside a custom
ControlTemplate, bind internal properties with TemplateBinding or
RelativeSource TemplatedParent. Keep the inherited DataContext available
to the caller. A ContextMenu opens in a separate presentation tree.
Use its PlacementTarget for explicit references to the owner.

## Bind an editor and a command

```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:s="https://substrate.dev/wpf"
        Title="Search">
    <StackPanel Margin="16">
        <s:SubstrateModernTextBox
            AutomationProperties.Name="Search query"
            Placeholder="Search"
            LeadingIcon="{s:Material Icon=Search}"
            ShowClearButton="True"
            Text="{Binding Query, UpdateSourceTrigger=PropertyChanged}" />
        <s:SubstrateButton Content="_Search" Command="{Binding SearchCommand}" />
    </StackPanel>
</Window>
```

```csharp
using Substrate.Core;

public sealed class SearchViewModel : SubstrateObject
{
    public SearchViewModel(Func<string, CancellationToken, Task> search)
    {
        SearchCommand = new AsyncSubstrateCommand(
            (_, token) => search(Query, token),
            _ => !string.IsNullOrWhiteSpace(Query));
    }

    public AsyncSubstrateCommand SearchCommand { get; }

    public string Query
    {
        get => Get<string?>() ?? "";
        set
        {
            if (Set<string?>(value))
                SearchCommand.RaiseCanExecuteChanged();
        }
    }
}
```

Set the window's `DataContext` to the view model. To use the same editor
programmatically, create the control and install the WPF binding.

```csharp
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Icons;

var editor = new SubstrateModernTextBox
{
    Placeholder = "Search",
    LeadingIcon = IconFonts.Material.Search,
    ShowClearButton = true,
    DataContext = viewModel
};
AutomationProperties.SetName(editor, "Search query");
editor.SetBinding(TextBox.TextProperty, new Binding(nameof(SearchViewModel.Query))
{
    Mode = BindingMode.TwoWay,
    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
});
```

In `ModernTextEditMode.Deferred`, bind the committed model value to
`CommittedText` and use `Text` as the edit buffer. `ConfirmEdit()` writes the
buffer to the committed binding. `CancelEdit()` restores the committed value.
In integer or decimal mode, bind `NumericValue` when the model stores a
`decimal?`. `PendingNumericValue`, `IsNumericValid`, and `NumericError`
describe the current edit. Use `Minimum`, `Maximum`, `Increment`,
`DecimalPlaces`, and `ShowSpinButtons` to configure numeric input.
Choose one authoritative committed binding for deferred numeric edits.
Two independent WPF source updates cannot be committed atomically.

`SubstrateCommand<T>` and `AsyncSubstrateCommand<T>` accept compatible
parameters and expose `RaiseCanExecuteChanged()`. Await `ExecuteAsync` from
code, and pass the token into cancellable operations. The async command
exposes `IsExecuting`, `CanCancel` and `Cancel()`. A caller awaiting
`ExecuteAsync` observes faults. The WPF `ICommand.Execute` path reports
faults through `ExecutionFailed` when it has a subscriber and otherwise
propagates them through the async context.

While an async command is running, another call returns without starting or
queuing work. Cancellation requests the supplied token. The operation must
observe it. A matching cancellation ends normally. Use UI commands on the UI
thread, as notifications run on the calling or captured context. Untyped and
nullable parameters accept null. A non-nullable value type rejects null.

Use native `Button.Command` for normal button actions. Generated event
commands such as `TextChangedCommand` or `SelectionChangedCommand` also
support native CLR event subscribers. By default the command parameter is the
native event args. A configured command parameter supplies its current value,
including explicit `null`.

## Themes, icons and custom controls

`Themes/Generic.xaml` is discovered through WPF theme metadata. The default
control styles work with an empty application resource collection. To select
a palette or make its semantic brushes available to application styles, call
`ThemeManager.Initialize(Theme.Dark)` after creating the WPF application.
Use `ThemeManager.Apply("Light")` to update existing controls. Register custom
palettes with `ThemeManager.Register(new Theme(name, dictionaryUri))`. Use the
same keys and value types as the [built-in palettes](../Substrate.PresentationFramework/Themes/Palettes).
The built-in item templates use the palette's `Substrate.HighlightedItem`
border style to scope `Substrate.Brush.MutedForeground` for active selections
and hover. Use dynamic resources for secondary text that should follow these
states. Local colours and brushes captured with StaticResource stay local.

Use `<s:IconBlock Icon="{s:Material Icon=Search}" />` or
`<s:IconBlock Icon="{s:Mdl2 Icon=Setting}" />`. C# can use
`IconFonts.Material.Search` or construct an `IconDescriptor` from a typed
enum value and its provider's `FontFamily`. Material Symbols Outlined is
embedded in PresentationFramework. MDL2 uses the installed Segoe MDL2 Assets
family. Give icon-only interactive controls an accessible name.

Subclass a Substrate control for application behavior. Register new properties
on the subclass using the [property guide](PROPERTY-INFRASTRUCTURE.md).
Override `DefaultStyleKey` and place a style in the owning assembly's
`Themes/Generic.xaml` if the subclass needs a distinct automatic template.
Preserve native template parts including `PART_ContentHost` for text editors,
`PART_EditableTextBox` and `PART_Popup` for a combo box, and
`PART_SelectedContentHost` for tabs. Prefer native content presenters and item
hosts so item generation and template selectors keep working.

Within the framework, extend a generated class in a handwritten partial or
add a style to `Themes/Styles/StyleOverrides.xaml`. The generation tool owns
`Generated/SubstrateControls.cs` and `Generated/DefaultStyles.xaml`. See [the
framework review](FRAMEWORK-REVIEW.md) for the coverage of each control.

## Dependency injection and navigation

Use `AddSubstrateNavigation()` alone for navigation or
`AddSubstrateOverlays()` alone for an overlay registry. Resolve window
dependencies from a window scope. The window's parameterless constructor
needs no services. For injection, pass the overlay service, overlay
enumeration and optional console through the base constructor.

`AddSubstrate()` registers a navigation service, a DI-aware view-model factory
and a scoped overlay service. The navigation service and its factory default
to singletons, with one presenter per service. To create an independent
navigation stack for each scope, register the scoped services first.

```csharp
using Microsoft.Extensions.DependencyInjection;
using Substrate.Core.Services;
using Substrate.DependencyInjection;
using Substrate.DependencyInjection.Services;

services.AddScoped<IViewModelFactory, ServiceProviderViewModelFactory>();
services.AddScoped<INavigationService, NavigationService>();
services.AddSubstrate();
```

Resolve a separate service for each concurrent navigation host. Assign it
through the host's `NavigationService` dependency property. Define implicit
WPF data templates for the destination view-model types. In this fragment,
`local` maps to the CLR namespace containing the view and view model.

```xml
<Window.Resources>
    <DataTemplate DataType="{x:Type local:ResultsViewModel}">
        <local:ResultsView />
    </DataTemplate>
</Window.Resources>
<s:SubstrateNavigationHost NavigationService="{Binding Navigation}"
                          Transition="Fade" />
```

Call `await navigation.NavigateToAsync<ResultsViewModel>(query)`. The
factory supplies its constructor dependencies. Override
`OnNavigatedToAsync(object? parameter)` to receive the query, and
`CanNavigateFromAsync()` to veto leaving a view. Await back, forward,
refresh, and replace operations as well. Use distinct service instances
when nesting navigation hosts.

Invoke navigation on the UI dispatcher when a presenter is attached. Await
transitions without blocking that dispatcher. Put implicit data templates
on the host, containing window or application before navigation. The nearest
matching template wins for the same data type. Leave the host's Content to
the service. The surrounding DataContext remains the shell's, while a data
template sees the destination instance. Do not set the view's DataContext
to a second view model. To navigate an existing object, pass it directly to
`NavigateToAsync(instance)`.

Registered destinations follow their DI lifetimes. Use scoped registrations
for a shared editor in one window, or transient for a fresh view model on
each new navigation. Unregistered destinations use constructor activation.
History holds references. Back, forward and refresh reuse instances. Replace
discards the current entry and forward history. Navigation never disposes
view models. Dispose the DI scope when its window closes and manage externally
created objects yourself. Register disposable models so DI tracks them.

## Preview.4 development changes

The published Preview.3 examples below still apply to existing callers.
Custom implementations of `IOverlayService` need four new events
(`ToastRequested`, `InfoBarRequested`, `InfoBarHideRequested` and
`DialogRequested`) and the five methods in this example. Rebuild those
implementations before upgrading. Use one DI scope per window. Pass
`ServiceLifetime.Scoped` to `AddSubstrate` for per-window navigation too.

```csharp
using Substrate.Core.Overlays;

static async Task RenameAsync(IOverlayService overlays)
{
    var name = await overlays.ShowPromptAsync("Enter a name", "Rename");
    if (name is null)
        return;

    if (name.Length == 0)
    {
        overlays.ShowInfoBar("Enter a non-empty name.", NotificationSeverity.Warning);
        return;
    }

    overlays.HideInfoBar();
    var result = await overlays.ShowDialogAsync($"Use {name}?", "Confirm", DialogButtons.YesNo);
    if (result == DialogResult.Yes)
        overlays.ShowToast($"Selected {name}", NotificationSeverity.Success);
}
```

Call after the window template is attached. The built-in presenter handles
one modal at a time. Missing presenters and concurrent requests return
`DialogResult.None` or a null prompt response. Escape, closing the window,
closing the dialog and replacing the template cancel an active request.
Enter in the prompt submits the current text, including an empty string.
Use the service for background notifications. Access controls and registered
overlay visibility on their UI dispatcher. Custom window templates need
`PART_ToastHost`, `PART_InfoBarHost`, `PART_ModalLayer` and
`PART_ModalPresenter` for the corresponding features. Preserve the stock
template's disabled underlay and keyboard navigation during modal display.

Other changes since Preview.3 include the optional Substrate.Logging package,
three-way conditional content, checkbox state and focus styling, and
`ModernTextEditMode.Debounced`. Set a positive `DebounceDelay` to enable
automatic confirmation. Bind the committed value to `CommittedText`.
Computed properties now track membership changes on observable collections.
Changing a property of an existing item does not raise a membership event.

## Overlays and developer console

```xml
<s:SubstrateWindow xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                   xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                   xmlns:s="https://substrate.dev/wpf">
    <s:SubstrateWindow.OverlayItems>
        <s:SubstrateDockableControl Title="Details" Bounds="24,24,300,180"
                                    Visibility="Collapsed">
            <TextBlock Text="Details about the selected item" />
        </s:SubstrateDockableControl>
    </s:SubstrateWindow.OverlayItems>
    <Grid />
</s:SubstrateWindow>
```

Add overlays through `OverlayItems` or `RegisterOverlay`. The window attaches
them to `PART_OverlayPresenter` when its template applies. Once attached, use
`ShowOverlay<T>()`, `HideOverlay<T>()` and `ToggleOverlay<T>()`. For DI, use one
scope per window. Resolve the window from that scope and dispose the scope
after the window closes.

```csharp
using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Controls;

public sealed class InspectorOverlay : SubstrateDockableControl
{
    public InspectorOverlay()
    {
        Title = "Inspector";
        Hide();
    }
}

public sealed class ShellWindow : SubstrateWindow
{
    public ShellWindow(IOverlayService service, IEnumerable<IOverlayable> overlays,
                       IDeveloperConsole? console = null)
        : base(service, overlays, console)
    {
#if DEBUG
        SetCurrentValue(CanShowDevConsoleProperty, console is not null);
#endif
    }
}
```

```csharp
services.AddSubstrate()
    .AddSubstrateOverlay<InspectorOverlay>()
    .AddTransient<ShellWindow>();
using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true
});
using var scope = provider.CreateScope();
var window = scope.ServiceProvider.GetRequiredService<ShellWindow>();
Application.Current.Run(window);
```

Add `Substrate.DeveloperTools` as a Debug-only package reference if Release
should omit the console assembly. In Debug startup code, import
`Substrate.DeveloperTools.DependencyInjection` and call
`services.AddSubstrateDeveloperTools().AddDeveloperTool<StatusTool>()`
before building the provider. Compile tool implementations only for Debug.
The Release framework package defaults `CanShowDevConsole` to `false`, even
when the application itself is built in Debug. The window above opts in when
DI supplies a console, which enables F12.

```csharp
using System.Windows;
using System.Windows.Controls;
using Substrate.DeveloperTools.Providers;
using Substrate.PresentationFramework.Icons;

public sealed class StatusTool : IDeveloperToolProvider
{
    public string Name => "Status";
    public string Description => "Current application status";
    public string Category => "Runtime";
    public IconDescriptor Icon => IconFonts.Material.Computer;
    public int Order => 0;
    public FrameworkElement CreateView() => new TextBlock { Text = "Ready" };
}
```

See the [sample application](../Substrate.TestApplication) for configuration
with a XAML window and the [package consumer](../tests/PackageConsumer) for a
conditional NuGet reference.

## Designer and runtime boundaries

Keep a parameterless constructor that calls InitializeComponent for
XAML-created windows and views. Supply runtime dependencies through startup
or the navigation service. Use an ignorable `d:DataContext` and
`d:DesignInstance` for editor hints. The designer does not construct the
application service provider. Clock updates, title-bar theme changes and
navigation attachment are suppressed when WPF reports design mode.

The host owns its internal presenter's opacity and render transform during
navigation. Use `Transition="None"` for immediate navigation. Application
animations honor `AnimationSettings.IsEnabled` and, by default, the Windows
client-area animation preference. A new animation on the same property
cancels the previous task. Cancellation retains the sampled value. Await
on the UI context and keep the dispatcher running through cleanup.
