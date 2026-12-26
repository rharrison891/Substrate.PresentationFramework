using Substrate.Core.Overlays;
using Substrate.PresentationFramework.Properties;
using System.Windows;
using System.Windows.Input;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Displays a modal choice and reports the result when dismissed.</summary>
public class SubstrateDialog : SubstrateDockableControl
{
    static SubstrateDialog()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateDialog),
            new FrameworkPropertyMetadata(typeof(SubstrateDialog)));
    }

    /// <summary>Identifies the <see cref="Buttons"/> dependency property.</summary>
    public static readonly DependencyProperty ButtonsProperty =
        Property.Register<DialogButtons, SubstrateDialog>(
            defaultValue: DialogButtons.OK);

    /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
    public static readonly DependencyProperty SeverityProperty =
        Property.Register<NotificationSeverity, SubstrateDialog>(
            defaultValue: NotificationSeverity.None);

    /// <summary>Identifies the <see cref="BodyTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty BodyTemplateProperty =
        Property.Register<DataTemplate?, SubstrateDialog>(
            defaultValue: null);

    /// <summary>Completes the dialog using a <see cref="DialogResult"/> command parameter.</summary>
    public static readonly RoutedCommand CompleteCommand =
        new(nameof(CompleteCommand), typeof(SubstrateDialog));

    /// <summary>Binds the completion command to this dialog.</summary>
    public SubstrateDialog()
    {
        CommandBindings.Add(
            new CommandBinding(
                CompleteCommand,
                OnCompleteCommand));
    }

    /// <summary>Gets or sets the template for the dialog body.</summary>
    public DataTemplate? BodyTemplate
    {
        get => Get<DataTemplate?>();
        set => Set(value);
    }

    /// <summary>Gets or sets the available choices.</summary>
    public DialogButtons Buttons
    {
        get => Get<DialogButtons>();
        set => Set(value);
    }

    /// <summary>Gets or sets the visual emphasis of the dialog.</summary>
    public NotificationSeverity Severity
    {
        get => Get<NotificationSeverity>();
        set => Set(value);
    }

    /// <summary>Gets the last choice, reset to None each time the dialog opens.</summary>
    public DialogResult Result { get; private set; }
        = DialogResult.None;

    /// <summary>Occurs after a visible dialog closes with a result.</summary>
    public event EventHandler<DialogResult>? Completed;

    /// <summary>Resets the previous result and displays the dialog.</summary>
    public override void Show()
    {
        Result = DialogResult.None;
        base.Show();
    }

    /// <summary>Keeps the dialog title within reach when moved inside a presenter.</summary>
    protected override void ApplyBounds(Rect bounds)
    {
        if (Parent is SubstrateOverlayPresenter presenter)
        {
            bounds.X = Math.Clamp(bounds.X, 0, Math.Max(0, presenter.ActualWidth - bounds.Width));
            bounds.Y = Math.Clamp(bounds.Y, 0, Math.Max(0, presenter.ActualHeight - bounds.Height));
        }

        base.ApplyBounds(bounds);
    }

    /// <summary>Closes the dialog with a cancellation result.</summary>
    public override void Hide()
    {
        Complete(DialogResult.Cancel);
    }

    /// <summary>Closes a visible dialog and reports the supplied result once.</summary>
    public void Complete(DialogResult result)
    {
        if (Visibility != Visibility.Visible)
            return;

        Result = result;

        base.Hide();

        Completed?.Invoke(this, result);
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
