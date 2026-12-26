using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Input;

namespace Substrate.PresentationFramework.Controls;

public class SubstrateDialog : SubstrateDockableControl
{

    static SubstrateDialog()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateDialog),
            new FrameworkPropertyMetadata(typeof(SubstrateDialog)));
    }

    public static readonly DependencyProperty ButtonsProperty =
        Property.Register<DialogButtons, SubstrateDialog>(
            defaultValue: DialogButtons.OK);

    public static readonly DependencyProperty SeverityProperty =
        Property.Register<NotificationSeverity, SubstrateDialog>(
            defaultValue: NotificationSeverity.None);

    public static readonly DependencyProperty BodyTemplateProperty =
    Property.Register<DataTemplate?, SubstrateDialog>(
        defaultValue: null);

    public DataTemplate? BodyTemplate
    {
        get => Get<DataTemplate?>();
        set => Set(value);
    }

    public DialogButtons Buttons
    {
        get => Get<DialogButtons>();
        set => Set(value);
    }

    public NotificationSeverity Severity
    {
        get => Get<NotificationSeverity>();
        set => Set(value);
    }

    public DialogResult Result { get; private set; }
        = DialogResult.None;

    public event EventHandler<DialogResult>? Completed;

    public override void Show()
    {
        Result = DialogResult.None;
        base.Show();
    }

    public override void Hide()
    {
        Complete(DialogResult.Cancel);
    }

    public void Complete(DialogResult result)
    {
        if (Visibility != Visibility.Visible)
            return;

        Result = result;

        base.Hide();

        Completed?.Invoke(this, result);
    }

    public static readonly RoutedCommand CompleteCommand =
    new(nameof(CompleteCommand), typeof(SubstrateDialog));

    public SubstrateDialog()
    {
        CommandBindings.Add(
            new CommandBinding(
                CompleteCommand,
                OnCompleteCommand));
    }

    private void OnCompleteCommand(
        object sender,
        ExecutedRoutedEventArgs e)
    {
        if (e.Parameter is DialogResult result)
        {
            e.Handled = true;
            Complete(result);
        }
    }
}
