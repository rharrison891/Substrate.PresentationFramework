using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Input;
using System.Windows.Threading;
using Substrate.Core;
using Substrate.Core.Services;
using Substrate.PresentationFramework.Animation;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Themes;
using P=Substrate.PresentationFramework.Properties.Property;
namespace Substrate.WpfTests;
internal static partial class Program
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(60);

    [STAThread]
    private static int Main()
    {
        var app=new Application { ShutdownMode=ShutdownMode.OnExplicitShutdown }; var failed=0; var count=0;
        void Test(string name, Action test)
        {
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
            try { test(); }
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
        Test("Native DP defaults, access, callback, coercion, validation, inheritance and clear",()=>{
            var p=new DerivedProbe(); Assert(p.Number==3); p.Number=7; Assert(p.Number==7 && p.LastOld==3 && p.LastNew==7);
            p.Number=40; Assert(p.Number==10); try { p.Number=-1; throw new Exception("Validation ignored"); } catch(ArgumentException) { }
            p.ClearNumber(); Assert(p.Number==3); Assert(P.Resolve(typeof(DerivedProbe),"Number")==Probe.NumberProperty);
        });
        Test("Read-only keys and controlled owner updates",()=>{
            var p=new Probe(); p.UpdateCount(8); Assert(p.Count==8 && Probe.CountProperty.ReadOnly);
            try { p.SetValue(Probe.CountProperty,9); throw new Exception("Read-only DP accepts public write"); } catch(InvalidOperationException) { }
        });
        Test("Native two-way bindings and SetCurrentValue preservation",()=>{
            var model=new Model { Number=5 }; var p=new Probe();
            BindingOperations.SetBinding(p,Probe.NumberProperty,new Binding(nameof(Model.Number)) { Source=model,Mode=BindingMode.TwoWay,UpdateSourceTrigger=UpdateSourceTrigger.PropertyChanged });
            Assert(p.Number==5); p.SetCurrentNumber(6); Pump(); Assert(BindingOperations.IsDataBound(p,Probe.NumberProperty) && model.Number==6);
            model.Number=8; Pump(); Assert(p.Number==8);
        });
        Test("Style setters and triggers use native precedence",()=>{
            var p=new Probe(); var style=new Style(typeof(Probe)); style.Setters.Add(new Setter(Probe.NumberProperty,4));
            var trigger=new Trigger { Property=UIElement.IsEnabledProperty,Value=false }; trigger.Setters.Add(new Setter(Probe.NumberProperty,9)); style.Triggers.Add(trigger);
            p.Style=style; Assert(p.Number==4); p.IsEnabled=false; Assert(p.Number==9); p.Number=2; Assert(p.Number==2);
        });
        Test("Native animation uses WPF storage",()=>{
            var p=new Probe(); p.BeginAnimation(Probe.LevelProperty,new DoubleAnimation(2,8,TimeSpan.FromSeconds(1)) { FillBehavior=FillBehavior.HoldEnd });
            var clock=new DoubleAnimation(2,8,TimeSpan.FromSeconds(1)).CreateClock(); p.ApplyAnimationClock(Probe.LevelProperty,clock);
            clock.Controller!.SeekAlignedToLastTick(TimeSpan.FromMilliseconds(500),TimeSeekOrigin.BeginTime);
            Assert(Math.Abs(p.Level-5)<0.1); p.BeginAnimation(Probe.LevelProperty,null); Assert(p.Level==2);
        });
        Test("Event commands preserve native events, CanExecute, replacement and explicit null",()=>{
            var button=new SubstrateButton(); var events=0; var first=new Command(); var second=new Command(); button.Click+=(_,_)=>events++;
            button.ClickCommand=first; button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Assert(events==1 && first.Count==1 && first.Last is RoutedEventArgs);
            button.ClickCommandParameter=null; button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Assert(first.Last==null);
            button.ClickCommand=second; second.Allow=false; button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Assert(first.Count==2 && second.Count==0);
            second.Allow=true; button.ClickCommandParameter="test"; button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Assert(second.Count==1 && Equals(second.Last,"test"));
            button.ClickCommand=null; button.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); Assert(second.Count==1 && events==5);
            var box=new SubstrateTextBox { TextChangedCommand=first }; box.Text="search"; Assert(first.Count>2 && first.Last is TextChangedEventArgs);
        });
        Test("Automatic Generic.xaml templates without an application palette", () =>
        {
            Assert(app.Resources.MergedDictionaries.Count == 0);
            var controls = new Control[]
            {
                new SubstrateButton { Content = "Button" },
                new SubstrateTextBox { Text = "Text" },
                new SubstrateCheckBox { Content = "Check" },
                new SubstrateComboBox(),
                new SubstrateContentControl { Content = "Content" },
                new SubstrateUserControl { Content = new TextBlock { Text = "User content" } },
                new SubstrateLabelledContent { Label = "Label", Content = "Value" },
                new SubstrateModernTextBox { Placeholder = "Text" },
                new SubstrateClock { IsRunning = false },
                new SubstrateNavigationHost(),
                new IconBlock(),
                new IconButton()
            };
            var panel = new StackPanel();
            foreach (var control in controls)
                panel.Children.Add(control);

            var window = new SubstrateWindow
            {
                Content = panel, Width = 400, Height = 500, ShowInTaskbar = false
            };
            try
            {
                window.Show();
                Pump();
                foreach (var control in controls.Prepend(window))
                {
                    control.ApplyTemplate();
                    Assert(control.Template != null, control.GetType().Name + " has no default template");
                    Assert(control.ReadLocalValue(FrameworkElement.StyleProperty) == DependencyProperty.UnsetValue);
                }

                var modern = controls.OfType<SubstrateModernTextBox>().Single();
                var labelled = controls.OfType<SubstrateLabelledContent>().Single();
                Assert(modern.Template.FindName("PART_ContentHost", modern) is ScrollViewer);
                Assert(labelled.Template.FindName("LabelContainer", labelled) is Border);
                // Theme styles must work before any application palette is applied.
                Assert(app.Resources.MergedDictionaries.Count == 0);
            }
            finally { window.Close(); }
        });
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
        Test("Native editor templates preserve editing, scrolling and bindings", VerifyEditors);
        Test("Button variants and tab headers use native automation and content", VerifyButtonsAndTabs);
        Test("List and tree templates preserve container selectors and virtualisation", VerifyItemsControls);
        Test("ComboBox editing, selection and popup scrolling retain their native parts", VerifyComboBox);
        Test("Expander preserves directional placement and automation", VerifyExpander);
        Test("Deferred ModernTextBox commits preserve the source binding", VerifyDeferredBinding);
        Test("A window detaches overlays on template replacement and close", VerifyOverlayLifecycle);
        Test("Scoped windows and developer consoles are independent", VerifyWindowScopes);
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
            var window = new Window { Width = 400, Height = 300, Content = outer, ShowInTaskbar = false };
            try
            {
                window.Show();
                Pump();
                Assert(ReferenceEquals(outerService.Presenter, outer));
                Assert(outerService.NavigateToAsync(outerView).GetAwaiter().GetResult());
                Pump();
                var presenter = (ContentPresenter)outer.Template.FindName("PART_Presenter", outer);
                var nestedContent = (ContentControl)template.FindName("NestedContent", presenter);
                nestedContent.Content = inner;
                Pump();
                Assert(ReferenceEquals(innerService.Presenter, inner));
                Assert(innerService.NavigateToAsync(innerView).GetAwaiter().GetResult());
                Assert(ReferenceEquals(inner.Content, innerView) && ReferenceEquals(outer.Content, outerView));
                nestedContent.Content = null;
                Pump();
                Assert(innerService.Presenter == null);
            }
            finally { window.Close(); }
            Pump();
            Assert(outerService.Presenter == null);
        });
        Test("All palettes load and update existing controls at runtime", () =>
        {
            ThemeManager.Initialize();
            var button = new PressedButtonProbe { Content = "Pressed", PressedBackground = Brushes.Purple };
            var window = new SubstrateWindow { Content = button, Width = 400, Height = 300, ShowInTaskbar = false };
            try
            {
                window.Show();
                button.SetPressed();
                foreach (var theme in ThemeManager.Themes)
                {
                    ThemeManager.Apply(theme.Name);
                    Pump();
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
        app.Shutdown(); Console.WriteLine($"{count-failed}/{count} Windows WPF tests passed."); return failed==0?0:1;
    }

    private static void Assert(bool result, string message = "Assertion failed")
    {
        if (!result)
            throw new InvalidOperationException(message);
    }

    private static void Pump() =>
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
}
internal class Probe : SubstrateButton
{
    public static readonly DependencyProperty NumberProperty=P.Register<int,Probe>(3,callbacks:PropertyCallbacks.Changed|PropertyCallbacks.Coerce|PropertyCallbacks.Validate,flags:FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);
    private static readonly DependencyPropertyKey CountPropertyKey=P.RegisterReadOnly<int,Probe>();
    public static readonly DependencyProperty CountProperty=CountPropertyKey.DependencyProperty;
    public static readonly DependencyProperty LevelProperty=P.Register<double,Probe>(2);
    public int Number { get=>Get<int>(); set=>Set(value); }
    public int Count=>Get<int>();
    public double Level { get=>Get<double>(); set=>Set(value); }
    public int LastOld,LastNew;
    private void OnNumberChanged(int oldValue,int newValue) { LastOld=oldValue; LastNew=newValue; }
    private int OnNumberCoerce(int value)=>Math.Min(value,10);
    private static bool OnNumberValidate(int value)=>value>=0;
    public void UpdateCount(int count)=>SetReadOnly(CountPropertyKey,count);
    public void SetCurrentNumber(int number)=>SetCurrent(number,nameof(Number));
    public void ClearNumber()=>ClearProperty(nameof(Number));
}
internal sealed class DerivedProbe : Probe { }
internal sealed class Model : SubstrateObject { public int Number { get=>Get<int>(); set=>Set(value); } }
internal sealed class Command : ICommand
{
    public bool Allow=true; public int Count; public object? Last;
    public bool CanExecute(object? p)=>Allow;
    public void Execute(object? p) { Count++; Last=p; }
    public event EventHandler? CanExecuteChanged { add {} remove {} }
}

internal sealed class NavigationProbe : SubstrateViewModel { }
