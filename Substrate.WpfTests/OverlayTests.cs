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
    private static void VerifyModalRequests()
    {
        var window = new SubstrateWindow { Width = 600, Height = 400 };
        var service = window.OverlayService;
        Assert(service.ShowDialogAsync("Detached").Result == DialogResult.None);
        try
        {
            InitializeDetached(window);
            window.ApplyTemplate();
            var presenter = (SubstrateOverlayPresenter)window.Template.FindName("PART_ModalPresenter", window);
            foreach (var buttons in Enum.GetValues<DialogButtons>())
            {
                var task = service.ShowDialogAsync("Choose", buttons: buttons);
                var dialog = presenter.Children.OfType<SubstrateDialog>().Single();
                Assert(dialog.Buttons == buttons && !task.IsCompleted);
                Assert(service.ShowDialogAsync("Concurrent").Result == DialogResult.None);
                dialog.Complete(DialogResult.Cancel);
                dialog.Complete(DialogResult.OK);
                Assert(task.Result == DialogResult.Cancel && presenter.Children.Count == 0);
            }

            void Fail(object? sender, DialogRequest request) => throw new InvalidOperationException();
            service.DialogRequested += Fail;
            var failed = service.ShowDialogAsync("Subscriber failed");
            service.DialogRequested -= Fail;
            Assert(failed.Exception?.InnerException is InvalidOperationException);
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while (presenter.Children.Count != 0 && timeout.Elapsed < TimeSpan.FromSeconds(2))
                RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
            Assert(presenter.Children.Count == 0, "A failed request left a modal dialog behind.");

            var prompt = service.ShowPromptAsync("Value", initialValue: "original");
            var editor = presenter.Children.OfType<SubstratePrompt>().Single();
            editor.InputText = string.Empty;
            editor.Move(-5000, -5000);
            Assert(editor.Bounds.X >= 0 && editor.Bounds.Y >= 0);
            editor.Complete(DialogResult.OK);
            Assert(prompt.Wait(TimeSpan.FromSeconds(2)) && prompt.Result == string.Empty);

            var pending = service.ShowDialogAsync("Replace");
            window.Template = new ControlTemplate(typeof(SubstrateWindow));
            window.ApplyTemplate();
            Assert(pending.IsCompletedSuccessfully && pending.Result == DialogResult.Cancel);
        }
        finally
        {
            window.Close();
        }
    }

    private static void VerifyDesktopControls()
    {
        var check = new SubstrateCheckBox { IsThreeState = true, Content = "Check" };
        var text = new SubstrateModernTextBox
        {
            EditMode = ModernTextEditMode.Debounced,
            DebounceDelay = TimeSpan.FromMilliseconds(25)
        };
        var panel = new StackPanel { Children = { check, text } };
        var window = new SubstrateWindow { Content = panel, Width = 650, Height = 450, ShowInTaskbar = false };
        var service = window.OverlayService;
        Task<string?>? pending = null;
        try
        {
            window.Show();
            window.Activate();
            RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
            Assert(text.Focus());
            var box = (Border)check.Template.FindName("Box", check);
            var position = box.TranslatePoint(default, check);
            Assert(check.Focus());
            window.UpdateLayout();
            Assert(position == box.TranslatePoint(default, check));
            foreach (var value in new bool?[] { true, null, false, true, false, null })
            {
                check.IsChecked = value;
                Assert(((UIElement)check.Template.FindName("Mark", check)).IsVisible == (value == true));
                Assert(((UIElement)check.Template.FindName("Mixed", check)).IsVisible == (value is null));
            }

            var commits = 0;
            text.EditConfirmed += (_, _) => commits++;
            text.Text = "cancel";
            text.CancelEdit();
            text.Text = "old";
            text.Text = "last";
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while (commits == 0 && timeout.Elapsed < TimeSpan.FromSeconds(2))
                RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
            Assert(commits == 1 && text.CommittedText == "last");

            foreach (var (buttons, results) in new[]
            {
                (DialogButtons.OK, new[] { DialogResult.OK }),
                (DialogButtons.OKCancel, new[] { DialogResult.OK, DialogResult.Cancel }),
                (DialogButtons.YesNo, new[] { DialogResult.Yes, DialogResult.No }),
                (DialogButtons.YesNoCancel, new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel })
            })
            {
                foreach (var result in results)
                {
                    var task = service.ShowDialogAsync("Choose", buttons: buttons);
                    RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
                    var dialog = Visuals<SubstrateDialog>(window).Single();
                    var actions = Visuals<Button>(dialog).Where(button =>
                        button.IsVisible && button.Command == SubstrateDialog.CompleteCommand).ToArray();
                    Assert(actions.Length == results.Length);
                    var action = actions.Single(button => Equals(button.CommandParameter, result));
                    SubstrateDialog.CompleteCommand.Execute(action.CommandParameter, action);
                    Assert(task.IsCompletedSuccessfully && task.Result == result);
                }
            }

            pending = service.ShowPromptAsync("Closing");
        }
        finally
        {
            window.Close();
        }
        Assert(pending.Wait(TimeSpan.FromSeconds(2)) && pending.Result is null);
    }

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

            first.CanMaximize = true;
            first.ToggleMaximize();
            Assert(first.IsMaximized);
            first.ToggleMaximize();
            Assert(!first.IsMaximized && first.Bounds == bounds.Bounds);
            first.CanResize = true;
            foreach (var (dock, edge, width, height) in new[]
            {
                (OverlayDock.Left, ResizeDirection.Right, 310, 300),
                (OverlayDock.Right, ResizeDirection.Left, 290, 300),
                (OverlayDock.Top, ResizeDirection.Bottom, 300, 310),
                (OverlayDock.Bottom, ResizeDirection.Top, 300, 290)
            })
            {
                first.DockPosition = dock;
                first.SetCurrentValue(SubstrateDockableControl.BoundsProperty, new Rect(0, 0, 300, 300));
                first.Resize(edge, 10, 10);
                Assert(first.Bounds.Size == new Size(width, height));
            }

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

                var service = first.OverlayService;
                var prompt = service.ShowPromptAsync("Name");
                RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
                var input = Visuals<SubstrateModernTextBox>(first).Single();
                Assert(input.IsKeyboardFocusWithin && !editor.IsEnabled,
                    $"Focus {Keyboard.FocusedElement}, editor enabled {editor.IsEnabled}, input enabled {input.IsEnabled}");
                Assert(first.PressF12() && !firstConsole.IsVisible);
                input.SetCurrentValue(TextBox.TextProperty, "edited");
                AccessKeyManager.ProcessKey(null, "\r", false);
                RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
                Assert(prompt.Wait(TimeSpan.FromSeconds(2)) && prompt.Result == "edited", "Prompt Enter");
                Assert(editor.IsKeyboardFocused && editor.IsEnabled, "Prompt focus restoration");

                var choice = service.ShowDialogAsync("Delete?", buttons: DialogButtons.YesNoCancel);
                RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
                var dialog = Visuals<SubstrateDialog>(first).Single();
                Assert(Visuals<Button>(dialog).Single(button => button.Name == "NoButton").IsKeyboardFocused);
                Assert(first.PressKey(Key.Escape) && choice.Result == DialogResult.Cancel);

                Task.Run(() => service.ShowInfoBar("First")).Wait();
                RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
                var bar = (SubstrateInfoBar)first.Template.FindName("PART_InfoBarHost", first);
                Assert(bar.IsOpen && Equals(bar.Content, "First"));
                service.ShowInfoBar("Second");
                Assert(Equals(bar.Content, "Second"));
                service.HideInfoBar();
                Assert(!bar.IsOpen);
                var host = (SubstrateToastHost)first.Template.FindName("PART_ToastHost", first);
                service.ShowToast("Dismiss");
                host.Children.OfType<SubstrateInfoBar>().Single().IsOpen = false;
                Assert(host.Children.Count == 0);
                service.ShowToast("Expire", duration: TimeSpan.FromMilliseconds(5));
                var timeout = System.Diagnostics.Stopwatch.StartNew();
                while (host.Children.Count != 0 && timeout.Elapsed < TimeSpan.FromSeconds(2))
                    RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
                Assert(host.Children.Count == 0);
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

        public bool PressF12() => PressKey(Key.F12);

        public bool PressKey(Key key)
        {
            var args = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(this), 0, key)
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
