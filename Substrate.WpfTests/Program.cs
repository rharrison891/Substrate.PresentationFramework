using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using Substrate.Core;
using Substrate.Core.Services;
using Substrate.PresentationFramework.Animation;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Themes;
using P = Substrate.PresentationFramework.Properties.Property;

namespace Substrate.WpfTests;

internal static partial class Program
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(60);

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length > 1 || (args.Length == 1 && args[0] != "--desktop"))
        {
            Console.Error.WriteLine("Usage: Substrate.WpfTests [--desktop]");
            return 2;
        }

        bool desktop = args.Length == 1;
        using var process = Process.GetCurrentProcess();
        Console.WriteLine($"WPF suite: {(desktop ? "CI and desktop" : "CI")} (user interactive: {Environment.UserInteractive}, session: {process.SessionId})");
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        var failed = 0;
        var count = 0;
        void Test(string name, Action test, bool requiresDesktop = false)
        {
            if (requiresDesktop && !desktop)
                return;

            count++;
            Console.WriteLine($"START {name} (timeout {TestTimeout.TotalSeconds:F0}s)");
            Console.Out.Flush();

            var elapsed = Stopwatch.StartNew();
            var completionLock = new object();
            var completed = false;
            // A blocked STA cannot service a dispatcher timer or clean up safely.
            using var watchdog = new System.Threading.Timer(_ =>
            {
                lock (completionLock)
                {
                    if (completed)
                        return;

                    Console.Error.WriteLine($"TIMEOUT {name} ({elapsed.Elapsed.TotalSeconds:F3}s elapsed, limit {TestTimeout.TotalSeconds:F0}s)");
                    Console.Error.Flush();
                    Environment.Exit(1);
                }
            }, null, TestTimeout, Timeout.InfiniteTimeSpan);

            Exception? failure = null;
            try
            {
                test();
            }
            catch (Exception exception) { failure = exception; }

            lock (completionLock)
            {
                completed = true;
                elapsed.Stop();
            }

            if (failure is null)
                Console.WriteLine($"PASS {name} ({elapsed.Elapsed.TotalSeconds:F3}s)");
            else
            {
                failed++;
                Console.WriteLine($"FAIL {name} ({elapsed.Elapsed.TotalSeconds:F3}s): {failure}");
            }
        }

        #region Dependency Properties and Commands

        Test("Native DP defaults, access, callback, coercion, validation, inheritance and clear", () =>
        {
            var p = new DerivedProbe();
            Assert(p.Number == 3);
            p.Number = 7;
            Assert(p.Number == 7 && p.LastOld == 3 && p.LastNew == 7);
            p.Number = 40;
            Assert(p.Number == 10);
            try
            {
                p.Number = -1;
                throw new Exception("Validation ignored");
            }
            catch (ArgumentException) { }
            p.ClearNumber();
            Assert(p.Number == 3);
            Assert(P.Resolve(typeof(DerivedProbe), "Number") == Probe.NumberProperty);
        });
        Test("Read-only keys and controlled owner updates", () =>
        {
            var p = new Probe();
            p.UpdateCount(8);
            Assert(p.Count == 8 && Probe.CountProperty.ReadOnly);
            try
            {
                p.SetValue(Probe.CountProperty, 9);
                throw new Exception("Read-only DP accepts public write");
            }
            catch (InvalidOperationException) { }
        });
        Test("Optional Binding Explorer registration", VerifyBindingRegistration);
        Test("Computed collection predicate switches conditional content", VerifyCollectionPredicate);
        Test("Binding Explorer discovery, updates and lifetime", VerifyBindings, requiresDesktop: true);
        Test("Logs tool registration, filters and shared history", VerifyLogs);
        Test("Native two-way bindings and SetCurrentValue preservation", () =>
        {
            var model = new Model { Number = 5 };
            var p = new Probe();
            BindingOperations.SetBinding(p, Probe.NumberProperty, new Binding(nameof(Model.Number)) { Source = model, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
            Assert(p.Number == 5);
            p.SetCurrentNumber(6);
            Assert(BindingOperations.IsDataBound(p, Probe.NumberProperty) && model.Number == 6);
            model.Number = 8;
            Assert(p.Number == 8);
        });
        Test("Style setters and triggers use native precedence", () =>
        {
            var p = new Probe();
            var style = new Style(typeof(Probe));
            style.Setters.Add(new Setter(Probe.NumberProperty, 4));
            var trigger = new Trigger { Property = UIElement.IsEnabledProperty, Value = false };
            trigger.Setters.Add(new Setter(Probe.NumberProperty, 9));
            style.Triggers.Add(trigger);
            p.Style = style;
            Assert(p.Number == 4);
            p.IsEnabled = false;
            Assert(p.Number == 9);
            p.Number = 2;
            Assert(p.Number == 2);
        });
        Test("Native animation uses WPF storage", () =>
        {
            var p = new Probe();
            p.BeginAnimation(Probe.LevelProperty, new DoubleAnimation(2, 8, TimeSpan.FromSeconds(1)) { FillBehavior = FillBehavior.HoldEnd });
            var clock = new DoubleAnimation(2, 8, TimeSpan.FromSeconds(1)).CreateClock();
            p.ApplyAnimationClock(Probe.LevelProperty, clock);
            clock.Controller!.SeekAlignedToLastTick(TimeSpan.FromMilliseconds(500), TimeSeekOrigin.BeginTime);
            Assert(Math.Abs(p.Level - 5) < 0.1);
            p.BeginAnimation(Probe.LevelProperty, null);
            Assert(p.Level == 2);
        });
        Test("Event commands preserve native events, CanExecute, replacement and explicit null", () =>
        {
            var button = new SubstrateButton();
            var events = 0;
            var first = new Command();
            var second = new Command();
            button.Click += (_, _) => events++;
            button.ClickCommand = first;
            button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert(events == 1 && first.Count == 1 && first.Last is RoutedEventArgs);
            button.ClickCommandParameter = null;
            button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert(first.Last == null);
            button.ClickCommand = second;
            second.Allow = false;
            button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert(first.Count == 2 && second.Count == 0);
            second.Allow = true;
            button.ClickCommandParameter = "test";
            button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert(second.Count == 1 && Equals(second.Last, "test"));
            button.ClickCommand = null;
            button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert(second.Count == 1 && events == 5);
            var box = new SubstrateTextBox { TextChangedCommand = first };
            box.Text = "search";
            Assert(first.Count > 2 && first.Last is TextChangedEventArgs);
        });

        #endregion

        #region Control Templates and Editing

        Test("Automatic Generic.xaml templates without an application palette", () => VerifyAutomaticTemplates(app, showWindow: false));
        Test("Automatic Generic.xaml templates in a shown window without an application palette",
            () => VerifyAutomaticTemplates(app, showWindow: true), requiresDesktop: true);
        Test("Clock text tracks native dependency-property updates", () =>
        {
            var clock = new SubstrateClock { IsRunning = false, DateFormat = "yyyy-MM-dd", TimeFormat = "HH:mm" };
            clock.SetValue(SubstrateClock.DateProperty, new DateOnly(2026, 12, 3));
            clock.SetValue(SubstrateClock.TimeProperty, new DateTime(2026, 12, 3, 11, 30, 0));
            Assert(clock.DateText == "2026-12-03" && clock.TimeText == "11:30");
        });
        Test("ModernTextBox small decimal round-trip and deferred editing", () =>
        {
            var box = new SubstrateModernTextBox
            {
                InputMode = TextInputMode.Decimal,
                NumericValue = 0.000000001m
            };
            Assert(box.IsNumericValid && box.PendingNumericValue == box.NumericValue);
            box.InputMode = TextInputMode.Text;
            box.EditMode = ModernTextEditMode.Deferred;
            box.CommittedText = "original";
            box.Text = "edited";
            Assert(box.HasPendingChanges && box.ConfirmEdit() && box.CommittedText == "edited");
            box.Text = "discard";
            box.CancelEdit();
            Assert(box.Text == "edited" && !box.HasPendingChanges);
        });
        Test("Generated styles resolve through Generic.xaml", VerifyGeneratedStyles);
        Test("Native and labelled content propagate CRM binding contexts", VerifyCustomerContexts);
        Test("Nested item and presenter templates follow selection", VerifyCustomerSelection);
        Test("Composite templates honour local corner radii and content settings", VerifyCompositeTemplates);
        Test("Native inheritance, dynamic resources and dispatcher access", VerifyPropertyInheritance);
        Test("Native editor templates preserve editing, scrolling and bindings", VerifyEditors);
        Test("Button variants and tab headers use native automation and content", VerifyButtonsAndTabs);
        Test("List and tree templates preserve container selectors and virtualisation", VerifyItemsControls);
        Test("ComboBox editing, selection and popup template retain their native parts", VerifyComboBox);
        Test("Maximised chrome preserves consumer padding and restores", VerifyWindowInset, requiresDesktop: true);
        Test("ComboBox opens its native popup with themed item containers", VerifyComboBoxPopup, requiresDesktop: true);
        Test("Expander preserves directional placement and automation", VerifyExpander);
        Test("Deferred ModernTextBox commits preserve the source binding", VerifyDeferredBinding);
        Test("ModernTextBox keyboard traversal and editing", VerifyModernTextBoxFocus, requiresDesktop: true);

        #endregion

        #region Window Overlays and Navigation

        Test("A window detaches overlays on template replacement and close", VerifyOverlayLifecycle);
        Test("Modal requests complete once and release their presenter", VerifyModalRequests);
        Test("Desktop checkbox, debounce and modal actions", VerifyDesktopControls, requiresDesktop: true);
        Test("Scoped windows and developer consoles are independent", () => VerifyWindowScopes(desktop: false));
        Test("F12 developer console toggling is scoped to its own window",
            () => VerifyWindowScopes(desktop: true), requiresDesktop: true);
        Test("Nested navigation hosts use independent services and detach on unload", () =>
        {
            var outerService = new NavigationService();
            var innerService = new NavigationService();
            var outer = new SubstrateNavigationHost { NavigationService = outerService, Transition = NavigationTransition.None };
            var inner = new SubstrateNavigationHost { NavigationService = innerService, Transition = NavigationTransition.None };
            var outerView = new NavigationProbe();
            var innerView = new NavigationProbe();
            var template = new DataTemplate(typeof(NavigationProbe))
            {
                VisualTree = new FrameworkElementFactory(typeof(ContentControl), "NestedContent")
            };
            outer.ContentTemplate = template;
            // Native Loaded/Unloaded delivery needs a presentation source.
            using var source = new HwndSource(new HwndSourceParameters("Navigation lifecycle")
            {
                Width = 400,
                Height = 300,
                WindowStyle = 0
            });
            try
            {
                source.RootVisual = outer;
                Layout(outer, new Size(400, 300));
                RunDispatcherThrough(DispatcherPriority.Loaded);
                Assert(ReferenceEquals(outerService.Presenter, outer));
                AssertCompletedNavigation(outerService.NavigateToAsync(outerView));
                Layout(outer, new Size(400, 300));
                var presenter = (ContentPresenter)outer.Template.FindName("PART_Presenter", outer);
                var nestedContent = (ContentControl)template.FindName("NestedContent", presenter);
                nestedContent.Content = inner;
                Layout(outer, new Size(400, 300));
                RunDispatcherThrough(DispatcherPriority.Loaded);
                Assert(ReferenceEquals(innerService.Presenter, inner));
                AssertCompletedNavigation(innerService.NavigateToAsync(innerView));
                Assert(ReferenceEquals(inner.Content, innerView) && ReferenceEquals(outer.Content, outerView));
                nestedContent.Content = null;
                RunDispatcherThrough(DispatcherPriority.Loaded);
                Assert(innerService.Presenter == null);
            }
            finally { source.RootVisual = null; }
            RunDispatcherThrough(DispatcherPriority.Loaded);
            Assert(outerService.Presenter == null);
        });
        Test("Navigation respects scoped DI registrations and disposal", VerifyNavigationScopes);
        Test("Design mode preserves sample state without runtime activation", () =>
        {
            var service = new NavigationService();
            var sample = new Customer { FirstName = "Design sample" };
            var clock = new SubstrateClock { Time = new DateTime(2000, 1, 1) };
            var host = new SubstrateNavigationHost { NavigationService = service };
            var title = new SubstrateTitleBar();
            var label = new SubstrateLabelledContent { Label = "Sample", Content = new TextBox() };
            var root = new StackPanel { DataContext = sample, Children = { host, clock, title, label } };
            System.ComponentModel.DesignerProperties.SetIsInDesignMode(root, true);
            using var source = new HwndSource(new HwndSourceParameters("Designer probe") { Width = 300, Height = 200, WindowStyle = 0 });
            try
            {
                source.RootVisual = root;
                Layout(root, new Size(300, 200));
                RunDispatcherThrough(DispatcherPriority.ContextIdle);
                Assert(host.IsLoaded && System.ComponentModel.DesignerProperties.GetIsInDesignMode(host));
                Assert(service.Presenter == null, "The designer activated navigation");
                Assert(clock.Time.Year == 2000 && label.DataContext == sample && label.Template != null);
                title.SelectedTheme = Theme.Light;
                Assert(!ThemeManager.IsInitialized, "The designer applied a runtime theme");
            }
            finally { source.RootVisual = null; }
        });
        Test("Navigation templates use the nearest WPF resource", VerifyTemplateScope, requiresDesktop: true);

        #endregion

        #region Animations and Themes

        Test("Animation cancellation, reversal, completion and bindings", VerifyAnimationLifetime);
        Test("All palettes load and update existing controls at runtime", () =>
        {
            ThemeManager.Initialize();
            var button = new PressedButtonProbe { Content = "Pressed", PressedBackground = Brushes.Purple };
            var window = new SubstrateWindow { Content = button };
            try
            {
                InitializeDetached(window);
                window.ApplyTemplate();
                Layout(button, new Size(400, 300));
                button.SetPressed();
                foreach (var theme in ThemeManager.Themes)
                {
                    ThemeManager.Apply(theme.Name);
                    button.UpdateLayout();
                    var palette = new ResourceDictionary { Source = theme.ResourceDictionaryUri };
                    Assert(palette["Substrate.Brush.Foreground"] is Brush && palette["Substrate.CornerRadius"] is CornerRadius, theme.Name);
                    Assert(!string.IsNullOrWhiteSpace(theme.DisplayName) && theme.Description != null && theme.Author != null && theme.Icon != null, theme.Name);
                    Assert(ReferenceEquals(ThemeManager.CurrentTheme, theme), theme.Name);
                    Assert(window.Background is SolidColorBrush actual
                        && palette["Substrate.Brush.Background"] is SolidColorBrush expected
                        && actual.Color == expected.Color, theme.Name + " did not update window background");
                    var chrome = (Border)button.Template.FindName("Root", button);
                    Assert(chrome.Background == Brushes.Purple
                        && chrome.GetValue(System.Windows.Documents.TextElement.ForegroundProperty) is SolidColorBrush pressed
                        && palette["Substrate.Brush.PressedForeground"] is SolidColorBrush expectedPressed
                        && pressed.Color == expectedPressed.Color, theme.Name + " did not update the pressed state");
                    Assert(app.Resources.MergedDictionaries.Count == 1);
                }
            }
            finally { window.Close(); }
        });
        Test("Selected item secondary text and popup theme changes", VerifyPaletteContrast, requiresDesktop: true);

        #endregion

        app.Shutdown();
        Console.WriteLine($"{count - failed}/{count} Windows WPF tests passed.");
        return failed == 0 ? 0 : 1;
    }

    private static void VerifyModernTextBoxFocus()
    {
        var before = new Button();
        var after = new Button();
        var icon = Substrate.PresentationFramework.Icons.IconFonts.Mdl2.Info;
        var boxes = new SubstrateModernTextBox[]
        {
            new(),
            new() { EditMode = ModernTextEditMode.Deferred, ShowEditButtons = true, ShowUndoRedoButtons = true },
            new() { EditMode = ModernTextEditMode.Debounced, DebounceDelay = TimeSpan.FromMilliseconds(50),
                LeadingIcon = icon, TrailingIcon = icon },
            new() { InputMode = TextInputMode.Integer, ShowSpinButtons = true }
        };
        var panel = new StackPanel();
        panel.Children.Add(before);
        foreach (var box in boxes)
        {
            box.Text = "12";
            box.SelectAllOnFocus = true;
            box.ShowClearButton = true;
            panel.Children.Add(new SubstrateLabelledContent { Label = "Value", Content = box });
        }
        panel.Children.Add(after);
        var window = new Window { Content = panel, Width = 420, Height = 320, ShowInTaskbar = false };
        try
        {
            window.Show();
            window.Activate();
            RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
            Assert(before.Focus());
            foreach (var box in boxes)
            {
                Move(FocusNavigationDirection.Next, box);
                Assert(box.SelectedText == "12");
                box.SelectedText = "34";
                Assert(box.Text == "34");
            }
            Move(FocusNavigationDirection.Next, after);
            foreach (var box in boxes.Reverse())
                Move(FocusNavigationDirection.Previous, box);
            Move(FocusNavigationDirection.Previous, before);

            var editor = boxes[2];
            editor.LeadingCommand = new Command();
            editor.TrailingCommand = new Command();
            window.UpdateLayout();
            var host = (ScrollViewer)editor.Template.FindName("PART_ContentHost", editor);
            host.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
            {
                RoutedEvent = Mouse.PreviewMouseDownEvent
            });
            Assert(editor.IsKeyboardFocused && editor.SelectedText == editor.Text);
            foreach (var name in new[] { "LeadingAction", "TrailingAction" })
            {
                var button = (Button)editor.Template.FindName(name, editor);
                Move(FocusNavigationDirection.Next, button);
                foreach (var keyEvent in new[] { Keyboard.KeyDownEvent, Keyboard.KeyUpEvent })
                    button.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(button),
                        0, Key.Space)
                    {
                        RoutedEvent = keyEvent
                    });
                Assert(button.Command is Command { Count: 1 }, name);
            }
            Move(FocusNavigationDirection.Next, boxes[3]);
        }
        finally { window.Close(); }

        static void Move(FocusNavigationDirection direction, Control expected)
        {
            var current = (UIElement)Keyboard.FocusedElement;
            Assert(current.MoveFocus(new TraversalRequest(direction)) && expected.IsKeyboardFocused,
                $"{direction} from {current} expected {expected}, got {Keyboard.FocusedElement}.");
        }
    }

    private static void VerifyWindowInset()
    {
        var padding = new Thickness(2, 3, 4, 5);
        var window = new SubstrateWindow
        {
            Width = 480,
            Height = 320,
            ShowInTaskbar = false,
            Padding = padding,
            Content = new Button()
        };
        try
        {
            window.Show();
            var outer = (Border)window.Template.FindName("PART_OuterBorder", window);
            var inner = (Border)window.Template.FindName("PART_Border", window);
            foreach (var state in new[] { WindowState.Normal, WindowState.Maximized, WindowState.Normal })
            {
                window.WindowState = state;
                window.UpdateLayout();
                Assert(window.WindowState == state && inner.Padding == padding);
                Assert(outer.Padding == new Thickness(state == WindowState.Maximized ? 8 : 0));
                var title = Visuals<SubstrateTitleBar>(inner).Single();
                var buttons = Visuals<IconButton>(title).Where(b => b.IsVisible).ToArray();
                Assert(buttons.Length == 3);
                Assert(buttons.Any(b => b.Command == (state == WindowState.Maximized
                    ? SystemCommands.RestoreWindowCommand : SystemCommands.MaximizeWindowCommand)));

                var available = new Rect(inner.RenderSize);
                foreach (FrameworkElement element in buttons.Cast<FrameworkElement>()
                    .Append(title).Append((Button)window.Content))
                {
                    var bounds = element.TransformToAncestor(inner).TransformBounds(new Rect(element.RenderSize));
                    Assert(bounds.Width > 0 && bounds.Height > 0 && available.Contains(bounds));
                }
            }
        }
        finally { window.Close(); }
    }

    private static void VerifyAutomaticTemplates(Application app, bool showWindow)
    {
        TraceStep("Check application palette resources");
        Assert(app.Resources.MergedDictionaries.Count == 0);
        var controls = new Control[]
        {
            CreateControl(nameof(SubstrateButton), () => new SubstrateButton { Content = "Button" }),
            CreateControl(nameof(SubstrateTextBox), () => new SubstrateTextBox { Text = "Text" }),
            CreateControl(nameof(SubstrateCheckBox), () => new SubstrateCheckBox { Content = "Check" }),
            CreateControl(nameof(SubstrateComboBox), () => new SubstrateComboBox()),
            CreateControl(nameof(SubstrateContentControl), () => new SubstrateContentControl { Content = "Content" }),
            CreateControl(nameof(SubstrateUserControl), () => new SubstrateUserControl { Content = new TextBlock { Text = "User content" } }),
            CreateControl(nameof(SubstrateLabelledContent), () => new SubstrateLabelledContent { Label = "Label", Content = "Value" }),
            CreateControl(nameof(SubstrateModernTextBox), () => new SubstrateModernTextBox { Placeholder = "Text" }),
            CreateControl(nameof(SubstrateClock), () => new SubstrateClock { IsRunning = false }),
            CreateControl(nameof(SubstrateNavigationHost), () => new SubstrateNavigationHost()),
            CreateControl(nameof(IconBlock), () => new IconBlock()),
            CreateControl(nameof(IconButton), () => new IconButton())
        };
        var panel = new StackPanel();
        foreach (var control in controls)
        {
            TraceStep($"Parent {control.GetType().Name} in the control tree");
            panel.Children.Add(control);
        }

        TraceStep("Construct SubstrateWindow");
        var window = new SubstrateWindow
        {
            Width = 400,
            Height = 500,
            ShowInTaskbar = false
        };
        try
        {
            if (showWindow)
            {
                TraceStep("Attach the control tree to SubstrateWindow");
                window.Content = panel;
                window.SourceInitialized += (_, _) => TraceStep("Window.SourceInitialized");
                window.Activated += (_, _) => TraceStep("Window.Activated");
                window.Loaded += (_, _) => TraceStep("Window.Loaded");
                window.ContentRendered += (_, _) => TraceStep("Window.ContentRendered");
                TraceStep("Enter Window.Show()");
                window.Show();
                TraceStep("Window.Show() returned. Enter ApplicationIdle dispatcher wait");
                RunDispatcherThrough(DispatcherPriority.ApplicationIdle);
                TraceStep("ApplicationIdle dispatcher wait returned");
            }
            else
            {
                TraceStep("Initialize SubstrateWindow without creating a window handle");
                InitializeDetached(window);
            }

            foreach (var control in controls.Prepend(window))
            {
                TraceStep($"{control.GetType().Name}.ApplyTemplate()");
                control.ApplyTemplate();
                TraceStep($"{control.GetType().Name}: verify template and style source");
                Assert(control.Template != null, control.GetType().Name + " has no default template");
                Assert(control.ReadLocalValue(FrameworkElement.StyleProperty) == DependencyProperty.UnsetValue);
            }

            TraceStep("Measure the control tree");
            panel.Measure(new Size(400, 500));
            TraceStep("Arrange the control tree");
            panel.Arrange(new Rect(0, 0, 400, 500));
            TraceStep("Update control tree layout");
            panel.UpdateLayout();

            TraceStep("Verify window, editor and labelled content template parts");
            Assert(window.Template.FindName("PART_OverlayPresenter", window) is SubstrateOverlayPresenter);
            if (!showWindow)
                Assert(new WindowInteropHelper(window).Handle == IntPtr.Zero, "Template verification created a window handle.");

            var modern = controls.OfType<SubstrateModernTextBox>().Single();
            var labelled = controls.OfType<SubstrateLabelledContent>().Single();
            Assert(modern.Template.FindName("PART_ContentHost", modern) is ScrollViewer);
            Assert(labelled.Template.FindName("LabelContainer", labelled) is Border);
            // Theme styles must work before any application palette is applied.
            TraceStep("Recheck application palette resources");
            Assert(app.Resources.MergedDictionaries.Count == 0);
        }
        finally
        {
            TraceStep("Enter Window.Close()");
            window.Close();
            TraceStep("Window.Close() returned");
        }
    }

    private static void Assert(bool result, string message = "Assertion failed")
    {
        if (!result)
            throw new InvalidOperationException(message);
    }

    private static void Layout(FrameworkElement element, Size size)
    {
        element.ApplyTemplate();
        element.Measure(size);
        element.Arrange(new Rect(size));
        element.UpdateLayout();
    }

    // Standalone elements have no parent to trigger WPF's initialization.
    private static void InitializeDetached(FrameworkElement element)
    {
        element.BeginInit();
        element.EndInit();
    }

    private static void RunDispatcherThrough(DispatcherPriority priority) =>
        Dispatcher.CurrentDispatcher.Invoke(() => { }, priority, CancellationToken.None, TimeSpan.FromSeconds(10));

    private static void AssertCompletedNavigation(Task<bool> navigation)
    {
        Assert(navigation.IsCompleted, "Navigation with transitions disabled queued asynchronous work.");
        Assert(navigation.GetAwaiter().GetResult());
    }

    private static void TraceStep(string message)
    {
        Console.WriteLine($"  {message}");
        Console.Out.Flush();
    }

    private static Control CreateControl(string name, Func<Control> create)
    {
        TraceStep($"Construct {name}");
        return create();
    }
}

internal class Probe : SubstrateButton
{
    public static readonly DependencyProperty InheritedProperty = P.Register<int, Probe>(flags: FrameworkPropertyMetadataOptions.Inherits);
    public static readonly DependencyProperty NumberProperty = P.Register<int, Probe>(3, callbacks: PropertyCallbacks.Changed | PropertyCallbacks.Coerce | PropertyCallbacks.Validate, flags: FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);
    private static readonly DependencyPropertyKey CountPropertyKey = P.RegisterReadOnly<int, Probe>();
    public static readonly DependencyProperty CountProperty = CountPropertyKey.DependencyProperty;
    public static readonly DependencyProperty LevelProperty = P.Register<double, Probe>(2);
    public int Number
    {
        get => Get<int>(); set => Set(value);
    }

    public int Count => Get<int>();
    public double Level
    {
        get => Get<double>(); set => Set(value);
    }

    public int LastOld, LastNew;
    private void OnNumberChanged(int oldValue, int newValue)
    {
        LastOld = oldValue;
        LastNew = newValue;
    }

    private int OnNumberCoerce(int value) => Math.Min(value, 10);
    private static bool OnNumberValidate(int value) => value >= 0;
    public void UpdateCount(int count) => SetReadOnly(CountPropertyKey, count);
    public void SetCurrentNumber(int number) => SetCurrent(number, nameof(Number));
    public void ClearNumber() => ClearProperty(nameof(Number));
}

internal sealed class DerivedProbe : Probe
{
}

internal sealed class Model : SubstrateObject
{
    public int Number
    {
        get => Get<int>(); set => Set(value);
    }
}

internal sealed class Command : ICommand
{
    public bool Allow = true; public int Count; public object? Last;
    public bool CanExecute(object? p) => Allow;
    public void Execute(object? p)
    {
        Count++;
        Last = p;
    }

    public event EventHandler? CanExecuteChanged { add { } remove { } }
}

internal sealed class NavigationProbe : SubstrateViewModel
{
}
