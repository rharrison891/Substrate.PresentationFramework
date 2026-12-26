using Substrate.PresentationFramework.Icons;
using Substrate.PresentationFramework.Properties;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Substrate.PresentationFramework.Controls;

/// <summary>Selects the validation rules applied to the edit buffer.</summary>
public enum TextInputMode
{
    /// <summary>Accepts free-form text.</summary>
    Text,
    /// <summary>Accepts whole numbers.</summary>
    Integer,
    /// <summary>Accepts decimal values.</summary>
    Decimal,
}

/// <summary>Determines when changes become committed text.</summary>
public enum ModernTextEditMode
{
    /// <summary>Updates as the user types.</summary>
    Immediate,
    /// <summary>Waits for confirmation.</summary>
    Deferred,
    /// <summary>Confirms after the configured idle interval.</summary>
    Debounced,
}

/// <summary>Native text editing with optional transactional editing and visual affordances.</summary>
public class SubstrateModernTextBox : SubstrateTextBox
{
    private DispatcherTimer? _debounceTimer;
    private bool _synchronizing;
    private bool _numericSync;
    private bool _ready;
    private string _baseline = string.Empty;

    #region Constructors

    static SubstrateModernTextBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateModernTextBox),
            new FrameworkPropertyMetadata(typeof(SubstrateModernTextBox)));
    }

    /// <summary>Initializes editing commands and change tracking.</summary>
    public SubstrateModernTextBox()
    {
        CommandBindings.Add(new CommandBinding(ConfirmEditCommand, (_, e) => { ConfirmEdit(); e.Handled = true; },
            (_, e) => { e.CanExecute = CanConfirm; e.Handled = true; }));
        CommandBindings.Add(new CommandBinding(CancelEditCommand, (_, e) => { CancelEdit(); e.Handled = true; },
            (_, e) => { e.CanExecute = IsTransactionalEdit && HasPendingChanges; e.Handled = true; }));
        CommandBindings.Add(new CommandBinding(ClearTextCommand, (_, e) => { ClearText(); e.Handled = true; },
            (_, e) => { e.CanExecute = IsEnabled && !IsReadOnly && !IsEmpty; e.Handled = true; }));
        CommandBindings.Add(new CommandBinding(IncreaseCommand, (_, e) => { Spin(1); e.Handled = true; },
            (sender, e) => { e.CanExecute = TrySpin(1, out _); e.Handled = true; }));
        CommandBindings.Add(new CommandBinding(DecreaseCommand, (_, e) => { Spin(-1); e.Handled = true; },
            (sender, e) => { e.CanExecute = TrySpin(-1, out _); e.Handled = true; }));
        _ready = true;
        Loaded += (_, _) => { if (HasNumericBinding && !HasPendingChanges) OnNumericValueChanged(NumericValue); };
        Unloaded += (_, _) => StopDebounce();
        UpdateState();
    }

    #endregion

    #region Placeholder

    /// <summary>Identifies the <see cref="Placeholder"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderProperty =
        Property.Register<string?, SubstrateModernTextBox>(null);

    /// <summary>Text displayed when the editor is empty.</summary>
    public string? Placeholder { get => Get<string?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="PlaceholderForeground"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderForegroundProperty =
        Property.Register<Brush?, SubstrateModernTextBox>(null);

    /// <summary>Brush used for placeholder text.</summary>
    public Brush? PlaceholderForeground { get => Get<Brush?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="PlaceholderOpacity"/> dependency property.</summary>
    public static readonly DependencyProperty PlaceholderOpacityProperty =
        Property.Register<double, SubstrateModernTextBox>(1d, validate: v => double.IsFinite(v) && v >= 0 && v <= 1);

    /// <summary>Opacity of the placeholder text.</summary>
    public double PlaceholderOpacity { get => Get<double>(); set => Set(value); }

    #endregion

    #region Icons and Commands

    /// <summary>Identifies the <see cref="LeadingIcon"/> dependency property.</summary>
    public static readonly DependencyProperty LeadingIconProperty =
        Property.Register<IconDescriptor?, SubstrateModernTextBox>(null);

    /// <summary>Icon before the text.</summary>
    public IconDescriptor? LeadingIcon { get => Get<IconDescriptor?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="TrailingIcon"/> dependency property.</summary>
    public static readonly DependencyProperty TrailingIconProperty =
        Property.Register<IconDescriptor?, SubstrateModernTextBox>(null);

    /// <summary>Icon after the text.</summary>
    public IconDescriptor? TrailingIcon { get => Get<IconDescriptor?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="IconSize"/> dependency property.</summary>
    public static readonly DependencyProperty IconSizeProperty =
        Property.Register<double, SubstrateModernTextBox>(18d, validate: v => double.IsFinite(v) && v > 0 && v <= 35791);

    /// <summary>Display size shared by both icons.</summary>
    public double IconSize { get => Get<double>(); set => Set(value); }

    /// <summary>Identifies the <see cref="LeadingIconForeground"/> dependency property.</summary>
    public static readonly DependencyProperty LeadingIconForegroundProperty =
        Property.Register<Brush?, SubstrateModernTextBox>(null);

    /// <summary>Brush for the leading icon.</summary>
    public Brush? LeadingIconForeground { get => Get<Brush?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="TrailingIconForeground"/> dependency property.</summary>
    public static readonly DependencyProperty TrailingIconForegroundProperty =
        Property.Register<Brush?, SubstrateModernTextBox>(null);

    /// <summary>Brush for the trailing icon.</summary>
    public Brush? TrailingIconForeground { get => Get<Brush?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="LeadingCommand"/> dependency property.</summary>
    public static readonly DependencyProperty LeadingCommandProperty =
        Property.Register<ICommand?, SubstrateModernTextBox>(null);

    /// <summary>Command invoked by the leading icon.</summary>
    public ICommand? LeadingCommand { get => Get<ICommand?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="TrailingCommand"/> dependency property.</summary>
    public static readonly DependencyProperty TrailingCommandProperty =
        Property.Register<ICommand?, SubstrateModernTextBox>(null);

    /// <summary>Command invoked by the trailing icon.</summary>
    public ICommand? TrailingCommand { get => Get<ICommand?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="LeadingCommandParameter"/> dependency property.</summary>
    public static readonly DependencyProperty LeadingCommandParameterProperty =
        Property.Register<object?, SubstrateModernTextBox>(null);

    /// <summary>Argument passed to the leading command.</summary>
    public object? LeadingCommandParameter { get => Get<object?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="TrailingCommandParameter"/> dependency property.</summary>
    public static readonly DependencyProperty TrailingCommandParameterProperty =
        Property.Register<object?, SubstrateModernTextBox>(null);

    /// <summary>Argument passed to the trailing command.</summary>
    public object? TrailingCommandParameter { get => Get<object?>(); set => Set(value); }

    #endregion

    #region Editing Options

    /// <summary>Identifies the <see cref="ShowClearButton"/> dependency property.</summary>
    public static readonly DependencyProperty ShowClearButtonProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);

    /// <summary>Controls visibility of the clear button.</summary>
    public bool ShowClearButton { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="ShowEditButtons"/> dependency property.</summary>
    public static readonly DependencyProperty ShowEditButtonsProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);

    /// <summary>Controls visibility of the confirm and cancel buttons.</summary>
    public bool ShowEditButtons { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="ShowUndoRedoButtons"/> dependency property.</summary>
    public static readonly DependencyProperty ShowUndoRedoButtonsProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);

    /// <summary>Controls visibility of the undo and redo buttons.</summary>
    public bool ShowUndoRedoButtons { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="ShowCharacterCount"/> dependency property.</summary>
    public static readonly DependencyProperty ShowCharacterCountProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);

    /// <summary>Controls visibility of the character counter.</summary>
    public bool ShowCharacterCount { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="SelectAllOnFocus"/> dependency property.</summary>
    public static readonly DependencyProperty SelectAllOnFocusProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);

    /// <summary>Selects all text when the editor gains keyboard focus.</summary>
    public bool SelectAllOnFocus { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="CommitOnEnter"/> dependency property.</summary>
    public static readonly DependencyProperty CommitOnEnterProperty =
        Property.Register<bool, SubstrateModernTextBox>(true);

    /// <summary>Confirms pending single-line edits on Enter.</summary>
    public bool CommitOnEnter { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="CancelOnEscape"/> dependency property.</summary>
    public static readonly DependencyProperty CancelOnEscapeProperty =
        Property.Register<bool, SubstrateModernTextBox>(true);

    /// <summary>Reverts pending edits on Escape.</summary>
    public bool CancelOnEscape { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="CommitOnLostFocus"/> dependency property.</summary>
    public static readonly DependencyProperty CommitOnLostFocusProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);

    /// <summary>Attempts to confirm pending edits when focus leaves the control.</summary>
    public bool CommitOnLostFocus { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="FocusBorderBrush"/> dependency property.</summary>
    public static readonly DependencyProperty FocusBorderBrushProperty =
        Property.Register<Brush?, SubstrateModernTextBox>(null);

    /// <summary>Brush for the border shown during keyboard focus.</summary>
    public Brush? FocusBorderBrush { get => Get<Brush?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="FocusBorderThickness"/> dependency property.</summary>
    public static readonly DependencyProperty FocusBorderThicknessProperty =
        Property.Register<Thickness, SubstrateModernTextBox>(new Thickness(1));

    /// <summary>Thickness of the border shown during keyboard focus.</summary>
    public Thickness FocusBorderThickness { get => Get<Thickness>(); set => Set(value); }

    /// <summary>Identifies the <see cref="EditMode"/> dependency property.</summary>
    public static readonly DependencyProperty EditModeProperty =
        Property.Register<ModernTextEditMode, SubstrateModernTextBox>(ModernTextEditMode.Immediate, changed: (o, _, _) => o.ResetSession());

    /// <summary>Determines when the edit buffer is committed.</summary>
    public ModernTextEditMode EditMode { get => Get<ModernTextEditMode>(); set => Set(value); }

    /// <summary>Identifies the <see cref="CommittedText"/> dependency property.</summary>
    public static readonly DependencyProperty CommittedTextProperty =
        Property.Register<string, SubstrateModernTextBox>(string.Empty, changed: (o, _, value) => o.OnCommittedTextChanged(value), flags: FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);

    /// <summary>Gets or sets the accepted text used when reverting an edit.</summary>
    public string CommittedText { get => Get<string>(); set => Set(value); }

    private static readonly DependencyPropertyKey HasPendingChangesPropertyKey =
        Property.RegisterReadOnly<bool, SubstrateModernTextBox>(false);

    /// <summary>Identifies the <see cref="HasPendingChanges"/> dependency property.</summary>
    public static readonly DependencyProperty HasPendingChangesProperty = HasPendingChangesPropertyKey.DependencyProperty;

    /// <summary>Indicates whether a deferred or debounced edit differs from its starting value.</summary>
    public bool HasPendingChanges => Get<bool>();

    private static readonly DependencyPropertyKey CharacterCountPropertyKey =
        Property.RegisterReadOnly<int, SubstrateModernTextBox>(0);

    /// <summary>Identifies the <see cref="CharacterCount"/> dependency property.</summary>
    public static readonly DependencyProperty CharacterCountProperty = CharacterCountPropertyKey.DependencyProperty;

    /// <summary>Gets the current text length.</summary>
    public int CharacterCount => Get<int>();

    private static readonly DependencyPropertyKey IsEmptyPropertyKey =
        Property.RegisterReadOnly<bool, SubstrateModernTextBox>(true);

    /// <summary>Identifies the <see cref="IsEmpty"/> dependency property.</summary>
    public static readonly DependencyProperty IsEmptyProperty = IsEmptyPropertyKey.DependencyProperty;

    /// <summary>Indicates whether the edit buffer is empty.</summary>
    public bool IsEmpty => Get<bool>();

    /// <summary>Identifies the <see cref="DebounceDelay"/> dependency property.</summary>
    public static readonly DependencyProperty DebounceDelayProperty =
        Property.Register<TimeSpan, SubstrateModernTextBox>(
            TimeSpan.Zero,
            validate: v => v >= TimeSpan.Zero && v.TotalMilliseconds <= int.MaxValue,
            changed: (o, _, _) => o.ScheduleDebounce());

    /// <summary>Idle interval before automatic confirmation in debounced mode. Zero disables the timer.</summary>
    public TimeSpan DebounceDelay { get => Get<TimeSpan>(); set => Set(value); }

    #endregion

    #region Numeric Input

    /// <summary>Identifies the <see cref="InputMode"/> dependency property.</summary>
    public static readonly DependencyProperty InputModeProperty =
        Property.Register<TextInputMode, SubstrateModernTextBox>(TextInputMode.Text, changed: (o, _, _) => { if (o.HasNumericBinding) o.OnNumericValueChanged(o.NumericValue); else o.UpdateState(); });

    /// <summary>Selects text, integer or decimal input.</summary>
    public TextInputMode InputMode { get => Get<TextInputMode>(); set => Set(value); }

    /// <summary>Identifies the <see cref="ShowSpinButtons"/> dependency property.</summary>
    public static readonly DependencyProperty ShowSpinButtonsProperty =
        Property.Register<bool, SubstrateModernTextBox>(true);

    /// <summary>Controls visibility of numeric step buttons.</summary>
    public bool ShowSpinButtons { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="Minimum"/> dependency property.</summary>
    public static readonly DependencyProperty MinimumProperty =
        Property.Register<decimal?, SubstrateModernTextBox>(null, changed: (o, _, _) => o.UpdateState());

    /// <summary>Lower bound for numeric input, or null for no lower bound.</summary>
    public decimal? Minimum { get => Get<decimal?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="Maximum"/> dependency property.</summary>
    public static readonly DependencyProperty MaximumProperty =
        Property.Register<decimal?, SubstrateModernTextBox>(null, changed: (o, _, _) => o.UpdateState());

    /// <summary>Upper bound for numeric input, or null for no upper bound.</summary>
    public decimal? Maximum { get => Get<decimal?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="Increment"/> dependency property.</summary>
    public static readonly DependencyProperty IncrementProperty =
        Property.Register<decimal, SubstrateModernTextBox>(1m, validate: v => v > 0);

    /// <summary>Amount used for a single numeric step.</summary>
    public decimal Increment { get => Get<decimal>(); set => Set(value); }

    /// <summary>Identifies the <see cref="DecimalPlaces"/> dependency property.</summary>
    public static readonly DependencyProperty DecimalPlacesProperty =
        Property.Register<int?, SubstrateModernTextBox>(null, validate: v => v is null || (v >= 0 && v <= 28), changed: (o, _, _) => o.UpdateState());

    /// <summary>Limits decimal input to 0 through 28 fractional digits. Null leaves precision unrestricted by this setting.</summary>
    public int? DecimalPlaces { get => Get<int?>(); set => Set(value); }

    /// <summary>Identifies the <see cref="AllowMouseWheel"/> dependency property.</summary>
    public static readonly DependencyProperty AllowMouseWheelProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);

    /// <summary>Allows the mouse wheel to step a focused numeric editor.</summary>
    public bool AllowMouseWheel { get => Get<bool>(); set => Set(value); }

    /// <summary>Identifies the <see cref="NumericValue"/> dependency property.</summary>
    public static readonly DependencyProperty NumericValueProperty =
        Property.Register<decimal?, SubstrateModernTextBox>(null, changed: (o, _, v) => o.OnNumericValueChanged(v), flags: FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);

    /// <summary>Gets or sets the numeric value. Immediate edits publish valid input as it changes. Deferred and debounced edits publish on confirmation.</summary>
    public decimal? NumericValue { get => Get<decimal?>(); set => Set(value); }

    private static readonly DependencyPropertyKey IsNumericPropertyKey = Property.RegisterReadOnly<bool, SubstrateModernTextBox>(false);

    /// <summary>Identifies the <see cref="IsNumeric"/> dependency property.</summary>
    public static readonly DependencyProperty IsNumericProperty = IsNumericPropertyKey.DependencyProperty;

    /// <summary>Indicates whether numeric input is active.</summary>
    public bool IsNumeric => Get<bool>();

    private static readonly DependencyPropertyKey IsNumericValidPropertyKey = Property.RegisterReadOnly<bool, SubstrateModernTextBox>(true);

    /// <summary>Identifies the <see cref="IsNumericValid"/> dependency property.</summary>
    public static readonly DependencyProperty IsNumericValidProperty = IsNumericValidPropertyKey.DependencyProperty;

    /// <summary>Indicates whether the current numeric input passes validation.</summary>
    public bool IsNumericValid => Get<bool>();

    private static readonly DependencyPropertyKey PendingNumericValuePropertyKey = Property.RegisterReadOnly<decimal?, SubstrateModernTextBox>(null);

    /// <summary>Identifies the <see cref="PendingNumericValue"/> dependency property.</summary>
    public static readonly DependencyProperty PendingNumericValueProperty = PendingNumericValuePropertyKey.DependencyProperty;

    /// <summary>Gets the parsed value of the edit buffer before commitment.</summary>
    public decimal? PendingNumericValue => Get<decimal?>();

    private static readonly DependencyPropertyKey NumericErrorPropertyKey = Property.RegisterReadOnly<string, SubstrateModernTextBox>(string.Empty);

    /// <summary>Identifies the <see cref="NumericError"/> dependency property.</summary>
    public static readonly DependencyProperty NumericErrorProperty = NumericErrorPropertyKey.DependencyProperty;

    /// <summary>Gets the validation message for the current numeric input.</summary>
    public string NumericError => Get<string>();

    #endregion

    #region Commands and Events

    /// <summary>Requests confirmation of the pending edit.</summary>
    public static readonly RoutedUICommand ConfirmEditCommand = new("Confirm edit", nameof(ConfirmEditCommand), typeof(SubstrateModernTextBox));

    /// <summary>Requests restoration of the committed text.</summary>
    public static readonly RoutedUICommand CancelEditCommand = new("Cancel edit", nameof(CancelEditCommand), typeof(SubstrateModernTextBox));

    /// <summary>Requests an empty edit buffer.</summary>
    public static readonly RoutedUICommand ClearTextCommand = new("Clear text", nameof(ClearTextCommand), typeof(SubstrateModernTextBox));

    /// <summary>Requests one upward numeric step.</summary>
    public static readonly RoutedUICommand IncreaseCommand = new("Increase", nameof(IncreaseCommand), typeof(SubstrateModernTextBox));

    /// <summary>Requests one downward numeric step.</summary>
    public static readonly RoutedUICommand DecreaseCommand = new("Decrease", nameof(DecreaseCommand), typeof(SubstrateModernTextBox));

    /// <summary>Occurs when an edit is confirmed.</summary>
    public event EventHandler? EditConfirmed;

    /// <summary>Occurs when an edit is cancelled.</summary>
    public event EventHandler? EditCancelled;

    private bool IsTransactionalEdit => EditMode is ModernTextEditMode.Deferred or ModernTextEditMode.Debounced;

    private bool CanConfirm => IsEnabled && !IsReadOnly && IsTransactionalEdit && HasPendingChanges && IsNumericValid;

    #endregion

    #region Editing

    /// <summary>Copies the buffer to CommittedText. Returns false when validation rejects the update.</summary>
    public bool ConfirmEdit()
    {
        StopDebounce();

        if (!CanConfirm)
            return false;
        var pending = Text;
        _synchronizing = true;
        try
        {
            if (InputMode != TextInputMode.Text && HasNumericBinding)
            {
                PublishNumeric(PendingNumericValue);
                if (Validation.GetHasError(this))
                    return false;
            }
            SetCurrentValue(CommittedTextProperty, pending);
            GetBindingExpression(CommittedTextProperty)?.UpdateSource();
            if (Validation.GetHasError(this))
            {
                // Keep the pending buffer for correction; the source may reject the value.
                return false;
            }
        }
        finally { _synchronizing = false; UpdateState(); }
        _baseline = CommittedText ?? string.Empty;
        if (InputMode != TextInputMode.Text && !HasNumericBinding)
            PublishNumeric(PendingNumericValue);
        UpdateState();
        ResetUndoHistory();
        EditConfirmed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    /// <summary>Restores the last committed text.</summary>
    public void CancelEdit()
    {
        StopDebounce();
        if (!IsTransactionalEdit)
            return;
        _synchronizing = true;
        try
        {
            if (InputMode != TextInputMode.Text && HasNumericBinding)
                GetBindingExpression(NumericValueProperty)?.UpdateTarget();
            if (GetBindingExpression(CommittedTextProperty) is { } binding)
                binding.UpdateTarget();
            else
                SetCurrentValue(CommittedTextProperty, _baseline);
            _baseline = InputMode != TextInputMode.Text && HasNumericBinding ? FormatNumber(NumericValue) : CommittedText ?? string.Empty;
            SetCurrentValue(TextProperty, _baseline);
        }
        finally { _synchronizing = false; }
        ResetUndoHistory();
        UpdateState();
        EditCancelled?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Clears the edit buffer.</summary>
    public void ClearText()
    {
        if (!IsEnabled || IsReadOnly)
            return;
        // Use the native editing engine so clearing participates in undo.
        BeginChange();
        try
        { SelectAll(); SelectedText = string.Empty; }
        finally { EndChange(); }
        Focus();
    }

    private void OnCommittedTextChanged(string? value)
    {
        if (_ready && !_synchronizing && IsTransactionalEdit)
            ResetSession();
    }

    private void ResetSession()
    {
        StopDebounce();

        if (!_ready)
            return;
        if (IsTransactionalEdit)
        {
            _baseline = InputMode != TextInputMode.Text && HasNumericBinding ? FormatNumber(NumericValue) : CommittedText ?? string.Empty;
            _synchronizing = true;
            try
            { SetCurrentValue(TextProperty, _baseline); }
            finally { _synchronizing = false; }
            ResetUndoHistory();
        }
        UpdateState();
    }

    private void ResetUndoHistory()
    {
        if (!IsUndoEnabled)
            return;
        SetCurrentValue(IsUndoEnabledProperty, false);
        SetCurrentValue(IsUndoEnabledProperty, true);
    }

    private void UpdateState()
    {
        if (!_ready)
            return;
        SetValue(CharacterCountPropertyKey, Text?.Length ?? 0);
        SetValue(IsEmptyPropertyKey, string.IsNullOrEmpty(Text));
        SetValue(HasPendingChangesPropertyKey, IsTransactionalEdit &&
            !string.Equals(Text ?? string.Empty, _baseline, StringComparison.Ordinal));
        UpdateNumericState();
        CommandManager.InvalidateRequerySuggested();
    }

    /// <inheritdoc/>
    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);

        UpdateState();

        ScheduleDebounce();
    }

    /// <inheritdoc/>
    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        if (SelectAllOnFocus && ReferenceEquals(e.NewFocus, this))
            SelectAll();
    }

    /// <inheritdoc/>
    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (SelectAllOnFocus && !IsKeyboardFocusWithin && e.OriginalSource is DependencyObject source &&
            !IsInsideButton(source))
        {
            if (Focus())
            { SelectAll(); e.Handled = true; return; }
        }
        base.OnPreviewMouseLeftButtonDown(e);
    }

    private bool IsInsideButton(DependencyObject source)
    {
        for (DependencyObject? node = source; node != null && node != this;)
        {
            if (node is System.Windows.Controls.Primitives.ButtonBase)
                return true;
            node = node is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
        }
        return false;
    }

    #endregion

    #region Debounced Editing

    private void ScheduleDebounce()
    {
        StopDebounce();

        if (!_ready ||
            !IsLoaded ||
            _synchronizing ||
            _numericSync ||
            EditMode != ModernTextEditMode.Debounced ||
            DebounceDelay <= TimeSpan.Zero ||
            !CanConfirm)
            return;

        if (_debounceTimer is null)
        {
            _debounceTimer = new DispatcherTimer();
            _debounceTimer.Tick += OnDebounceTick;
        }

        _debounceTimer.Interval = DebounceDelay;
        _debounceTimer.Start();
    }

    private void OnDebounceTick(object? sender, EventArgs e)
    {
        StopDebounce();

        if (EditMode == ModernTextEditMode.Debounced)
            ConfirmEdit();
    }

    private void StopDebounce()
    {
        _debounceTimer?.Stop();
    }

    #endregion

    #region Numeric Editing

    private bool HasNumericBinding => BindingOperations.IsDataBound(this, NumericValueProperty);
    private CultureInfo NumberCulture => CultureInfo.CurrentCulture;

    // Use fixed-point text when no scale is specified so small decimals round-trip.
    private const string FlexibleDecimalFormat = "0.############################";

    private string FormatNumber(decimal? value) => value is null ? string.Empty :
        value.Value.ToString(InputMode == TextInputMode.Integer ? "0" :
            DecimalPlaces is int places ? "F" + places : FlexibleDecimalFormat, NumberCulture);

    private bool TryNumber(string text, out decimal value) => decimal.TryParse(text,
        InputMode == TextInputMode.Integer ? NumberStyles.Integer : NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
        NumberCulture, out value);

    private bool InRange(decimal value) => (Minimum is null || value >= Minimum.Value) &&
        (Maximum is null || value <= Maximum.Value);

    private bool HasPrecision(decimal value) => InputMode == TextInputMode.Integer ? decimal.Truncate(value) == value :
        DecimalPlaces is not int places || decimal.Round(value, places) == value;

    private void UpdateNumericState()
    {
        var numeric = InputMode != TextInputMode.Text;
        var parsed = TryNumber(Text ?? string.Empty, out var value);
        var empty = string.IsNullOrWhiteSpace(Text);
        var error = !numeric ? string.Empty : (Minimum is decimal lower && Maximum is decimal upper && lower > upper) ? "Minimum exceeds maximum." :
            empty ? string.Empty : !parsed ? "Enter a valid number." : !HasPrecision(value) ? "Too many decimal places." :
            !InRange(value) ? "Value is outside the permitted range." : string.Empty;
        SetValue(IsNumericPropertyKey, numeric);
        SetValue(IsNumericValidPropertyKey, error.Length == 0);
        SetValue(NumericErrorPropertyKey, error);
        SetValue(PendingNumericValuePropertyKey, numeric && parsed ? (decimal?)value : null);
        if (numeric && !_synchronizing && !_numericSync && error.Length == 0 && EditMode == ModernTextEditMode.Immediate)
            PublishNumeric(parsed ? value : null);
    }

    private void PublishNumeric(decimal? value)
    {
        _numericSync = true;
        try
        {
            SetCurrentValue(NumericValueProperty, value);
            GetBindingExpression(NumericValueProperty)?.UpdateSource();
        }
        finally { _numericSync = false; }
    }

    private void OnNumericValueChanged(decimal? value)
    {
        if (!_ready || _numericSync || _synchronizing || InputMode == TextInputMode.Text)
            return;

        StopDebounce();

        _numericSync = true;
        try
        {
            var text = FormatNumber(value);
            if (IsTransactionalEdit)
            {
                _baseline = text;
                SetCurrentValue(CommittedTextProperty, text);
            }
            SetCurrentValue(TextProperty, text);
            ResetUndoHistory();
        }
        finally { UpdateState(); _numericSync = false; }
    }

    private bool TrySpin(int direction, out decimal next)
    {
        next = 0;
        if (!IsEnabled || IsReadOnly || InputMode == TextInputMode.Text || (Minimum is decimal lower && Maximum is decimal upper && lower > upper))
            return false;
        var parsed = TryNumber(Text ?? string.Empty, out var current);
        if (!parsed && !string.IsNullOrWhiteSpace(Text))
            return false;
        try
        {
            var step = InputMode == TextInputMode.Integer ? Math.Max(1m, decimal.Truncate(Increment)) : Increment;
            next = parsed ? current + direction * step : 0m;
            if (Minimum is decimal min)
                next = Math.Max(min, next);
            if (Maximum is decimal max)
                next = Math.Min(max, next);
            if (InputMode == TextInputMode.Integer)
                next = decimal.Round(next, 0);
            else if (DecimalPlaces is int places)
                next = decimal.Round(next, places);
            return InRange(next) && HasPrecision(next) && (!parsed || next != current) &&
                (MaxLength == 0 || FormatNumber(next).Length <= MaxLength);
        }
        catch (OverflowException) { return false; }
    }

    /// <summary>Attempts a single numeric step. Returns false for directions other than 1 or -1 or when stepping is unavailable.</summary>
    public bool Spin(int direction)
    {
        if (direction != 1 && direction != -1 || !TrySpin(direction, out var next))
            return false;
        BeginChange();
        try
        { SelectAll(); SelectedText = FormatNumber(next); }
        finally { EndChange(); }
        return true;
    }

    /// <inheritdoc/>
    protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
    {
        if (AllowMouseWheel && IsKeyboardFocusWithin && e.Delta != 0 && Spin(Math.Sign(e.Delta)))
        { e.Handled = true; return; }
        base.OnPreviewMouseWheel(e);
    }

    #endregion

    #region Keyboard and Focus Handling

    /// <inheritdoc/>
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (InputMode != TextInputMode.Text && e.KeyboardDevice.Modifiers == ModifierKeys.None &&
            (e.Key == Key.Up || e.Key == Key.Down) && Spin(e.Key == Key.Up ? 1 : -1))
        { e.Handled = true; return; }
        if (IsTransactionalEdit && e.KeyboardDevice.Modifiers == ModifierKeys.None)
        {
            if (e.Key == Key.Enter && CommitOnEnter && !AcceptsReturn && HasPendingChanges)
            {
                ConfirmEdit();
                e.Handled = true;
                return;
            }
            if (e.Key == Key.Escape && CancelOnEscape && HasPendingChanges)
            { CancelEdit(); e.Handled = true; return; }
        }
        base.OnPreviewKeyDown(e);
    }

    /// <inheritdoc/>
    protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnIsKeyboardFocusWithinChanged(e);
        if (_ready && CommitOnLostFocus && !IsKeyboardFocusWithin && CanConfirm)
            ConfirmEdit();
    }

    #endregion
}
