using Microsoft.Extensions.DependencyInjection;
using Substrate.Core;
using Substrate.Core.Services;
using Substrate.DependencyInjection;
using Substrate.DependencyInjection.Services;
using Substrate.PresentationFramework.Animation;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Themes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;

namespace Substrate.WpfTests;

internal static partial class Program
{
    private sealed class ScopedView : SubstrateViewModel, IDisposable
    {
        public bool Disposed { get; private set; }
        public void Dispose() => Disposed = true;
    }

    private static void VerifyNavigationScopes()
    {
        using var provider = new ServiceCollection()
            .AddScoped<ScopedView>()
            .AddScoped<IViewModelFactory, ServiceProviderViewModelFactory>()
            .AddScoped<INavigationService, NavigationService>()
            .AddSubstrateNavigation().AddSubstrateNavigation()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        using var other = provider.CreateScope();
        var external = new ScopedView();
        ScopedView owned;
        using (var scope = provider.CreateScope())
        {
            var navigation = scope.ServiceProvider.GetRequiredService<INavigationService>();
            Assert(navigation != other.ServiceProvider.GetRequiredService<INavigationService>());
            owned = scope.ServiceProvider.GetRequiredService<ScopedView>();
            AssertCompletedNavigation(navigation.NavigateToAsync<ScopedView>());
            Assert(ReferenceEquals(owned, navigation.CurrentViewModel), "Navigation bypassed a scoped registration");
            AssertCompletedNavigation(navigation.NavigateToAsync(external));
            AssertCompletedNavigation(navigation.GoBackAsync());
            Assert(ReferenceEquals(owned, navigation.CurrentViewModel) && !owned.Disposed);
        }
        Assert(owned.Disposed && !external.Disposed);
        external.Dispose();
    }

    private static void VerifyTemplateScope()
    {
        static DataTemplate View(string source)
        {
            var text = new FrameworkElementFactory(typeof(TextBlock));
            text.SetValue(TextBlock.TextProperty, source);
            return new DataTemplate(typeof(NavigationProbe)) { VisualTree = text };
        }
        var key = new DataTemplateKey(typeof(NavigationProbe));
        var app = Application.Current;
        var previous = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(app.Dispatcher));
        app.Resources.Add(key, View("app"));
        try
        {
            foreach (var scope in new[] { "app", "window", "host" })
            {
                var service = new NavigationService();
                var shell = new object();
                var host = new SubstrateNavigationHost { NavigationService = service, Transition = NavigationTransition.None };
                var window = new SubstrateWindow { ShowInTaskbar = false, Width = 400, Height = 250, Content = host, DataContext = shell };
                if (scope != "app")
                    window.Resources.Add(key, View("window"));
                if (scope == "host")
                    host.Resources.Add(key, View("host"));
                try
                {
                    window.Show();
                    RunDispatcherThrough(DispatcherPriority.ContextIdle);
                    var model = new NavigationProbe();
                    AssertCompletedNavigation(service.NavigateToAsync(model));
                    window.UpdateLayout();
                    var rendered = Visuals<TextBlock>(host).Single();
                    Assert(rendered.Text == scope && rendered.DataContext == model && host.DataContext == shell, scope);
                    host.Transition = NavigationTransition.FadeSlideLeft;
                    host.TransitionDuration = TimeSpan.FromMilliseconds(20);
                    var next = new NavigationProbe();
                    var navigation = service.NavigateToAsync(next);
                    Pump(navigation);
                    Assert(navigation.Result && !host.IsTransitioning && host.Content == next && host.DataContext == shell);
                    var presenter = (ContentPresenter)host.Template.FindName("PART_Presenter", host);
                    Assert(!presenter.HasAnimatedProperties && presenter.Opacity == 1 && presenter.RenderTransform.Value.IsIdentity);
                    host.TransitionDuration = TimeSpan.FromSeconds(1);
                    var interrupted = service.GoBackAsync();
                    host.NavigationService = null;
                    Pump(interrupted);
                    Assert(interrupted.Result && service.Presenter == null && !host.IsTransitioning && !presenter.HasAnimatedProperties);
                    host.NavigationService = service;
                    Assert(host.Content == model && host.DataContext == shell);
                }
                finally { window.Close(); }
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                Assert(service.Presenter == null);
            }
        }
        finally
        {
            app.Resources.Remove(key);
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }

    private static void Pump(Task operation)
    {
        var frame = new DispatcherFrame();
        var dispatcher = Dispatcher.CurrentDispatcher;
        _ = operation.ContinueWith(_ => dispatcher.BeginInvoke(new Action(() => frame.Continue = false)), TaskScheduler.Default);
        Dispatcher.PushFrame(frame);
        if (!operation.IsCanceled)
            operation.GetAwaiter().GetResult();
    }

    private sealed class OpacityModel : SubstrateObject
    {
        public double Value { get => Get<double>(); set => Set(value); }
    }

    private static void VerifyAnimationLifetime()
    {
        var enabled = AnimationSettings.IsEnabled;
        var respect = AnimationSettings.RespectSystemSettings;
        try
        {
            AnimationSettings.IsEnabled = true;
            AnimationSettings.RespectSystemSettings = true;
            Assert(AnimationSettings.CanAnimate == SystemParameters.ClientAreaAnimation);
            AnimationSettings.RespectSystemSettings = false;
            var model = new OpacityModel { Value = .75 };
            var element = new Border();
            element.SetBinding(UIElement.OpacityProperty, new Binding("Value") { Source = model });
            var duration = TimeSpan.FromMilliseconds(40);
            var first = element.FadeOutAsync(TimeSpan.FromSeconds(2));
            var move = element.TranslateXAsync(14, duration);
            var reversal = element.FadeInAsync(duration);
            Assert(first.IsCanceled);
            Pump(Task.WhenAll(move, reversal));
            Assert(!element.HasAnimatedProperties && element.Opacity == 1 && element.RenderTransform.Value.OffsetX == 14);
            using var source = new CancellationTokenSource();
            var stopped = element.FadeOutAsync(TimeSpan.FromSeconds(1), cancellationToken: source.Token);
            source.Cancel();
            Pump(stopped);
            Assert(stopped.IsCanceled && !element.HasAnimatedProperties);
            model.Value = .4;
            Assert(element.Opacity == .4);
            AnimationSettings.IsEnabled = false;
            Assert(element.FadeOutAsync().IsCompletedSuccessfully && element.Opacity == 0);
            model.Value = .6;
            Assert(element.Opacity == .6 && BindingOperations.IsDataBound(element, UIElement.OpacityProperty));
            Assert(element.FadeOutAsync(cancellationToken: source.Token).IsCanceled && element.Opacity == .6);
        }
        finally
        {
            AnimationSettings.IsEnabled = enabled;
            AnimationSettings.RespectSystemSettings = respect;
        }
    }

    private static double Contrast(Brush a, Brush b)
    {
        static double Linear(byte component)
        {
            double x = component / 255d;
            return x <= .04045 ? x / 12.92 : Math.Pow((x + .055) / 1.055, 2.4);
        }
        static double Luminance(Color c) => .2126 * Linear(c.R) + .7152 * Linear(c.G) + .0722 * Linear(c.B) + .05;
        var x = Luminance(((SolidColorBrush)a).Color);
        var y = Luminance(((SolidColorBrush)b).Color);
        return Math.Max(x, y) / Math.Min(x, y);
    }

    private static void VerifyPaletteContrast()
    {
        var list = (SubstrateListBox)XamlReader.Parse($$"""
            <s:SubstrateListBox {{Namespaces}}>
                <s:SubstrateListBox.ItemTemplate>
                    <DataTemplate><TextBlock Text="{Binding}" Foreground="{DynamicResource Substrate.Brush.MutedForeground}" /></DataTemplate>
                </s:SubstrateListBox.ItemTemplate>
            </s:SubstrateListBox>
            """);
        list.Items.Add("customer");
        list.Items.Add("second");
        var menu = new SubstrateContextMenu { PlacementTarget = list, Items = { new SubstrateMenuItem { Header = "Copy" } } };
        var panel = new StackPanel { Children = { list } };
        var window = new SubstrateWindow { Width = 360, Height = 330, Content = panel, ShowInTaskbar = false };
        try
        {
            window.Show();
            window.Activate();
            RunDispatcherThrough(DispatcherPriority.ContextIdle);
            var row = (SubstrateListBoxItem)list.ItemContainerGenerator.ContainerFromIndex(0);
            list.SelectedIndex = 0;
            row.Focus();
            RunDispatcherThrough(DispatcherPriority.ContextIdle);
            Assert(Selector.GetIsSelectionActive(row), "Active selection requires keyboard focus");
            var root = (Border)row.Template.FindName("Root", row);
            var caption = Visuals<TextBlock>(row).Single();
            var combo = new SubstrateComboBoxItem { Content = "customer", ContentTemplate = list.ItemTemplate, IsSelected = true };
            var tab = new SubstrateTabItem { Header = "customer", HeaderTemplate = list.ItemTemplate, IsSelected = true };
            panel.Children.Add(combo);
            panel.Children.Add(tab);
            window.UpdateLayout();
            foreach (var theme in ThemeManager.Themes)
            {
                ThemeManager.Apply(theme);
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                Brush BrushFor(string key) => (Brush)list.FindResource("Substrate.Brush." + key);
                Assert(Contrast(caption.Foreground, root.Background) >= 4.5, $"{theme.Name} active muted text {Contrast(caption.Foreground, root.Background):F2}");
                Assert(Contrast(BrushFor("MutedForeground"), BrushFor("Secondary")) >= 4.5, theme.Name + " inactive selection");
                Assert(Contrast(BrushFor("PressedForeground"), BrushFor("Pressed")) >= 4.5, theme.Name);
                Assert(Contrast(BrushFor("SelectionForeground"), BrushFor("Hover")) >= 4.5, theme.Name);
                Assert(Contrast(BrushFor("DisabledForeground"), BrushFor("Disabled")) >= 4.5, theme.Name);
                Assert(((SolidColorBrush)caption.Foreground).Color == ((SolidColorBrush)BrushFor("SelectionForeground")).Color, theme.Name + " stale text");
                foreach (Control item in new Control[] { combo, tab })
                    Assert(Contrast(Visuals<TextBlock>(item).Single().Foreground, BrushFor("Selection")) >= 4.5, theme.Name + item.GetType().Name);
                var button = new SubstrateButton();
                InitializeDetached(button);
                Assert(button.Background == BrushFor("Surface"), "New control used stale palette");
            }
            list.SelectedIndex = 1;
            Assert(caption.Foreground == list.FindResource("Substrate.Brush.MutedForeground"));
            menu.IsOpen = true;
            foreach (var theme in new[] { Theme.Dark, Theme.Light })
            {
                ThemeManager.Apply(theme);
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                Assert(menu.IsOpen && menu.Background == list.FindResource("Substrate.Brush.Surface"));
            }
        }
        finally { menu.IsOpen = false; window.Close(); }
    }
}
