using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Substrate.Core;
using Substrate.Core.Overlays;
using Substrate.DependencyInjection;
using Substrate.PresentationFramework.Controls;

namespace Substrate.WpfTests;

internal static partial class Program
{
    private static void VerifyOverlayLifecycle()
    {
        var window = new SubstrateWindow { Width = 400, Height = 320, ShowInTaskbar = false };
        var first = new SubstrateDockableControl { Title = "First" };
        var second = new SubstrateDockableControl { Title = "Second" };
        window.RegisterOverlay(first);
        window.RegisterOverlay(first);
        window.RegisterOverlay(second);
        Assert(window.OverlayItems.Count == 2);
        try
        {
            InitializeDetached(window);
            window.ApplyTemplate();
            var original = (SubstrateOverlayPresenter)window.Template.FindName("PART_OverlayPresenter", window);
            Assert(original.Children.Count == 2 && window.OverlayService.Overlays.Count == 2);
            window.ShowOverlay<SubstrateDockableControl>();
            Assert(Panel.GetZIndex(first) > Panel.GetZIndex(second));

            var bounds = new BoundsModel { Bounds = new Rect(40, 40, 160, 150) };
            first.SetBinding(SubstrateDockableControl.BoundsProperty, new Binding(nameof(BoundsModel.Bounds))
            {
                Source = bounds,
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            });
            first.Move(10, 15);
            Assert(bounds.Bounds.Location == new Point(50, 55)
                && BindingOperations.IsDataBound(first, SubstrateDockableControl.BoundsProperty));

            window.Template = new ControlTemplate(typeof(SubstrateWindow))
            {
                VisualTree = new FrameworkElementFactory(typeof(SubstrateOverlayPresenter), "PART_OverlayPresenter")
            };
            window.ApplyTemplate();
            var replacement = (SubstrateOverlayPresenter)window.Template.FindName("PART_OverlayPresenter", window);
            Assert(original.Children.Count == 0 && replacement.Children.Count == 2 && window.OverlayService.Overlays.Count == 2);
            window.UnregisterOverlay(first);
            Assert(replacement.Children.Count == 1 && ReferenceEquals(window.OverlayService.Get<SubstrateDockableControl>(), second));
        }
        finally
        {
            window.Close();
        }
        Assert(window.OverlayService.Overlays.Count == 0, "Closing the window retained registrations.");
    }

    private static void VerifyWindowScopes(bool desktop)
    {
        var registrations = new ServiceCollection();
        registrations.AddSubstrate()
            .AddSubstrateOverlay<DockProbe>()
            .AddSubstrateOverlay<DockProbe>()
            .AddSubstrateDeveloperConsole<ConsoleProbe>()
            .AddTransient<WindowProbe>();
        using var provider = registrations.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var firstScope = provider.CreateScope();
        using var secondScope = provider.CreateScope();
        var first = firstScope.ServiceProvider.GetRequiredService<WindowProbe>();
        var second = secondScope.ServiceProvider.GetRequiredService<WindowProbe>();
        var editor = new TextBox { Text = "customer" };
        first.Content = editor;
        Assert(first.OverlayService == firstScope.ServiceProvider.GetRequiredService<IOverlayService>()
            && first.OverlayService != second.OverlayService);
        try
        {
            if (desktop)
            {
                first.Show();
                second.Show();
                RunDispatcherThrough(DispatcherPriority.Loaded);
            }
            else
            {
                InitializeDetached(first);
                InitializeDetached(second);
                first.ApplyTemplate();
                second.ApplyTemplate();
            }
            Assert(first.OverlayService.GetAll<DockProbe>().Count() == 1 && second.OverlayService.GetAll<DockProbe>().Count() == 1);
            var firstConsole = first.OverlayService.Get<IDeveloperConsole>()!;
            var secondConsole = second.OverlayService.Get<IDeveloperConsole>()!;
            Assert(firstConsole != secondConsole && !firstConsole.IsVisible && !secondConsole.IsVisible);
            if (desktop)
            {
                first.Activate();
                Assert(editor.Focus());
#if DEBUG
                Assert(first.CanShowDevConsole && first.PressF12() && firstConsole.IsVisible);
#else
                Assert(!first.CanShowDevConsole && !first.PressF12() && !firstConsole.IsVisible);
                first.CanShowDevConsole = true;
                Assert(first.PressF12() && firstConsole.IsVisible);
#endif
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                Assert(((ConsoleProbe)firstConsole).IsKeyboardFocusWithin, "F12 left focus outside the console");
                Assert(!secondConsole.IsVisible && first.PressF12() && !firstConsole.IsVisible);
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                Assert(editor.IsKeyboardFocused, "Closing the console did not restore focus");
                Assert(first.PressF12());
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                firstConsole.Hide();
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                Assert(editor.IsKeyboardFocused);
            }
        }
        finally
        {
            first.Close();
            try
            {
                Assert(first.OverlayService.Overlays.Count == 0 && second.OverlayService.Overlays.Count == 2);
            }
            finally { second.Close(); }
        }
        Assert(second.OverlayService.Overlays.Count == 0);
    }

    private sealed class DockProbe : SubstrateDockableControl;

    private sealed class ConsoleProbe : SubstrateDockableControl, IDeveloperConsole
    {
        public ConsoleProbe() { Content = new TextBox(); Hide(); }
    }

    private sealed class WindowProbe : SubstrateWindow
    {
        public WindowProbe(IOverlayService service, IEnumerable<IOverlayable> overlays, IDeveloperConsole console)
            : base(service, overlays, console)
        {
            ShowInTaskbar = false;
            Width = 400;
            Height = 300;
        }

        public bool PressF12()
        {
            var args = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(this), 0, Key.F12)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent
            };
            OnPreviewKeyDown(args);
            return args.Handled;
        }
    }

    private sealed class BoundsModel : SubstrateObject
    {
        public Rect Bounds { get => Get<Rect>(); set => Set(value); }
    }
}
