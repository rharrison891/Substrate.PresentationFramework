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

public enum TextInputMode { Text, Integer, Decimal }

public enum ModernTextEditMode { Immediate, Deferred, Debounced }

/// <summary>Native text editing with optional transactional editing and visual affordances.</summary>
public class SubstrateModernTextBox : SubstrateTextBox
{
    private bool _synchronizing;
    private bool _ready;
    private string _baseline = string.Empty;

    #region Constructor
    static SubstrateModernTextBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateModernTextBox),
            new FrameworkPropertyMetadata(typeof(SubstrateModernTextBox)));
    }

    #endregion

    #region Dependency properties
    public static readonly DependencyProperty PlaceholderProperty =
        Property.Register<string?, SubstrateModernTextBox>(null);
    public string? Placeholder { get => Get<string?>(); set => Set(value); }

    public static readonly DependencyProperty PlaceholderForegroundProperty =
        Property.Register<Brush?, SubstrateModernTextBox>(null);
    public Brush? PlaceholderForeground { get => Get<Brush?>(); set => Set(value); }

    public static readonly DependencyProperty PlaceholderOpacityProperty =
        Property.Register<double, SubstrateModernTextBox>(1d, validate: v => double.IsFinite(v) && v >= 0 && v <= 1);
    public double PlaceholderOpacity { get => Get<double>(); set => Set(value); }

    public static readonly DependencyProperty LeadingIconProperty =
        Property.Register<IconDescriptor?, SubstrateModernTextBox>(null);
    public IconDescriptor? LeadingIcon { get => Get<IconDescriptor?>(); set => Set(value); }

    public static readonly DependencyProperty TrailingIconProperty =
        Property.Register<IconDescriptor?, SubstrateModernTextBox>(null);
    public IconDescriptor? TrailingIcon { get => Get<IconDescriptor?>(); set => Set(value); }

    public static readonly DependencyProperty IconSizeProperty =
        Property.Register<double, SubstrateModernTextBox>(18d, validate: v => double.IsFinite(v) && v > 0 && v <= 35791);
    public double IconSize { get => Get<double>(); set => Set(value); }

    public static readonly DependencyProperty LeadingIconForegroundProperty =
        Property.Register<Brush?, SubstrateModernTextBox>(null);
    public Brush? LeadingIconForeground { get => Get<Brush?>(); set => Set(value); }

    public static readonly DependencyProperty TrailingIconForegroundProperty =
        Property.Register<Brush?, SubstrateModernTextBox>(null);
    public Brush? TrailingIconForeground { get => Get<Brush?>(); set => Set(value); }

    public static readonly DependencyProperty LeadingCommandProperty =
        Property.Register<ICommand?, SubstrateModernTextBox>(null);
    public ICommand? LeadingCommand { get => Get<ICommand?>(); set => Set(value); }

    public static readonly DependencyProperty TrailingCommandProperty =
        Property.Register<ICommand?, SubstrateModernTextBox>(null);
    public ICommand? TrailingCommand { get => Get<ICommand?>(); set => Set(value); }

    public static readonly DependencyProperty LeadingCommandParameterProperty =
        Property.Register<object?, SubstrateModernTextBox>(null);
    public object? LeadingCommandParameter { get => Get<object?>(); set => Set(value); }

    public static readonly DependencyProperty TrailingCommandParameterProperty =
        Property.Register<object?, SubstrateModernTextBox>(null);
    public object? TrailingCommandParameter { get => Get<object?>(); set => Set(value); }

    public static readonly DependencyProperty ShowClearButtonProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);
    public bool ShowClearButton { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty ShowEditButtonsProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);
    public bool ShowEditButtons { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty ShowUndoRedoButtonsProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);
    public bool ShowUndoRedoButtons { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty ShowCharacterCountProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);
    public bool ShowCharacterCount { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty SelectAllOnFocusProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);
    public bool SelectAllOnFocus { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty CommitOnEnterProperty =
        Property.Register<bool, SubstrateModernTextBox>(true);
    public bool CommitOnEnter { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty CancelOnEscapeProperty =
        Property.Register<bool, SubstrateModernTextBox>(true);
    public bool CancelOnEscape { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty CommitOnLostFocusProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);
    public bool CommitOnLostFocus { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty FocusBorderBrushProperty =
        Property.Register<Brush?, SubstrateModernTextBox>(null);
    public Brush? FocusBorderBrush { get => Get<Brush?>(); set => Set(value); }

    public static readonly DependencyProperty FocusBorderThicknessProperty =
        Property.Register<Thickness, SubstrateModernTextBox>(new Thickness(1));
    public Thickness FocusBorderThickness { get => Get<Thickness>(); set => Set(value); }

    public static readonly DependencyProperty EditModeProperty =
        Property.Register<ModernTextEditMode, SubstrateModernTextBox>(ModernTextEditMode.Immediate, changed: (o, _, _) => o.ResetSession());
    public ModernTextEditMode EditMode { get => Get<ModernTextEditMode>(); set => Set(value); }

    public static readonly DependencyProperty CommittedTextProperty =
        Property.Register<string, SubstrateModernTextBox>(string.Empty, changed: (o, _, value) => o.OnCommittedTextChanged(value), flags: FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);
    public string CommittedText { get => Get<string>(); set => Set(value); }

    private static readonly DependencyPropertyKey HasPendingChangesPropertyKey =
        Property.RegisterReadOnly<bool, SubstrateModernTextBox>(false);
    public static readonly DependencyProperty HasPendingChangesProperty = HasPendingChangesPropertyKey.DependencyProperty;
    public bool HasPendingChanges => Get<bool>();

    private static readonly DependencyPropertyKey CharacterCountPropertyKey =
        Property.RegisterReadOnly<int, SubstrateModernTextBox>(0);
    public static readonly DependencyProperty CharacterCountProperty = CharacterCountPropertyKey.DependencyProperty;
    public int CharacterCount => Get<int>();

    private static readonly DependencyPropertyKey IsEmptyPropertyKey =
        Property.RegisterReadOnly<bool, SubstrateModernTextBox>(true);
    public static readonly DependencyProperty IsEmptyProperty = IsEmptyPropertyKey.DependencyProperty;
    public bool IsEmpty => Get<bool>();

    // NumericValue is the committed value in deferred mode, and the live value otherwise.
    private bool _numericSync;
    public static readonly DependencyProperty InputModeProperty =
        Property.Register<TextInputMode, SubstrateModernTextBox>(TextInputMode.Text, changed: (o, _, _) => { if (o.HasNumericBinding) o.OnNumericValueChanged(o.NumericValue); else o.UpdateState(); });
    public TextInputMode InputMode { get => Get<TextInputMode>(); set => Set(value); }

    public static readonly DependencyProperty ShowSpinButtonsProperty =
        Property.Register<bool, SubstrateModernTextBox>(true);
    public bool ShowSpinButtons { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty MinimumProperty =
        Property.Register<decimal?, SubstrateModernTextBox>(null, changed: (o, _, _) => o.UpdateState());
    public decimal? Minimum { get => Get<decimal?>(); set => Set(value); }

    public static readonly DependencyProperty MaximumProperty =
        Property.Register<decimal?, SubstrateModernTextBox>(null, changed: (o, _, _) => o.UpdateState());
    public decimal? Maximum { get => Get<decimal?>(); set => Set(value); }

    public static readonly DependencyProperty IncrementProperty =
        Property.Register<decimal, SubstrateModernTextBox>(1m, validate: v => v > 0);
    public decimal Increment { get => Get<decimal>(); set => Set(value); }

    public static readonly DependencyProperty DecimalPlacesProperty =
        Property.Register<int?, SubstrateModernTextBox>(null, validate: v => v is null || (v >= 0 && v <= 28), changed: (o, _, _) => o.UpdateState());
    public int? DecimalPlaces { get => Get<int?>(); set => Set(value); }

    public static readonly DependencyProperty AllowMouseWheelProperty =
        Property.Register<bool, SubstrateModernTextBox>(false);
    public bool AllowMouseWheel { get => Get<bool>(); set => Set(value); }

    public static readonly DependencyProperty NumericValueProperty =
        Property.Register<decimal?, SubstrateModernTextBox>(null, changed: (o, _, v) => o.OnNumericValueChanged(v), flags: FrameworkPropertyMetadataOptions.BindsTwoWayByDefault);
    public decimal? NumericValue { get => Get<decimal?>(); set => Set(value); }

    private static readonly DependencyPropertyKey IsNumericPropertyKey = Property.RegisterReadOnly<bool, SubstrateModernTextBox>(false);
    public static readonly DependencyProperty IsNumericProperty = IsNumericPropertyKey.DependencyProperty;
    public bool IsNumeric => Get<bool>();

    private static readonly DependencyPropertyKey IsNumericValidPropertyKey = Property.RegisterReadOnly<bool, SubstrateModernTextBox>(true);
    public static readonly DependencyProperty IsNumericValidProperty = IsNumericValidPropertyKey.DependencyProperty;
    public bool IsNumericValid => Get<bool>();

    private static readonly DependencyPropertyKey PendingNumericValuePropertyKey = Property.RegisterReadOnly<decimal?, SubstrateModernTextBox>(null);
    public static readonly DependencyProperty PendingNumericValueProperty = PendingNumericValuePropertyKey.DependencyProperty;
    public decimal? PendingNumericValue => Get<decimal?>();

    private static readonly DependencyPropertyKey NumericErrorPropertyKey = Property.RegisterReadOnly<string, SubstrateModernTextBox>(string.Empty);
    public static readonly DependencyProperty NumericErrorProperty = NumericErrorPropertyKey.DependencyProperty;
    public string NumericError => Get<string>();

    public static readonly DependencyProperty DebounceDelayProperty = Property.Register<TimeSpan, SubstrateModernTextBox>(TimeSpan.Zero, validate: v => v >= TimeSpan.Zero && v.TotalMilliseconds <= int.MaxValue, changed: (o, _, _) => o.ScheduleDebounce());
    public TimeSpan DebounceDelay { get => Get<TimeSpan>(); set => Set(value); }

    private DispatcherTimer? _debounceTimer;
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
    #region Commands and events

    public static readonly RoutedUICommand ConfirmEditCommand = new("Confirm edit", nameof(ConfirmEditCommand), typeof(SubstrateModernTextBox));
    public static readonly RoutedUICommand CancelEditCommand = new("Cancel edit", nameof(CancelEditCommand), typeof(SubstrateModernTextBox));
    public static readonly RoutedUICommand ClearTextCommand = new("Clear text", nameof(ClearTextCommand), typeof(SubstrateModernTextBox));

    public static readonly RoutedUICommand IncreaseCommand = new("Increase", nameof(IncreaseCommand), typeof(SubstrateModernTextBox));
    public static readonly RoutedUICommand DecreaseCommand = new("Decrease", nameof(DecreaseCommand), typeof(SubstrateModernTextBox));

    public event EventHandler? EditConfirmed;
    public event EventHandler? EditCancelled;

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

    private bool CanConfirm => IsEnabled && !IsReadOnly && IsTransactionalEdit && HasPendingChanges && IsNumericValid;

    #endregion

    #region Editing

    /// <summary>Copies the buffer to CommittedText. Returns false when validation rejects the update.</summary>
    public bool ConfirmEdit()
    {
        StopDebounce();

        if (!CanConfirm) return false;
        var pending = Text;
        _synchronizing = true;
        try
        {
            if (InputMode != TextInputMode.Text && HasNumericBinding)
            {
                PublishNumeric(PendingNumericValue);
                if (Validation.GetHasError(this)) return false;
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
        if (InputMode != TextInputMode.Text && !HasNumericBinding) PublishNumeric(PendingNumericValue);
        UpdateState();
        ResetUndoHistory();
        EditConfirmed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public void CancelEdit()
    {
        StopDebounce();
        if (!IsTransactionalEdit) return;
        _synchronizing = true;
        try
        {
            if (InputMode != TextInputMode.Text && HasNumericBinding)
                GetBindingExpression(NumericValueProperty)?.UpdateTarget();
            if (GetBindingExpression(CommittedTextProperty) is { } binding) binding.UpdateTarget();
            else SetCurrentValue(CommittedTextProperty, _baseline);
            _baseline = InputMode != TextInputMode.Text && HasNumericBinding ? FormatNumber(NumericValue) : CommittedText ?? string.Empty;
            SetCurrentValue(TextProperty, _baseline);
        }
        finally { _synchronizing = false; }
        ResetUndoHistory();
        UpdateState();
        EditCancelled?.Invoke(this, EventArgs.Empty);
    }

    public void ClearText()
    {
        if (!IsEnabled || IsReadOnly) return;
        // Use the native editing engine so clearing participates in undo.
        BeginChange();
        try { SelectAll(); SelectedText = string.Empty; }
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

        if (!_ready) return;
        if (IsTransactionalEdit)
        {
            _baseline = InputMode != TextInputMode.Text && HasNumericBinding ? FormatNumber(NumericValue) : CommittedText ?? string.Empty;
            _synchronizing = true;
            try { SetCurrentValue(TextProperty, _baseline); }
            finally { _synchronizing = false; }
            ResetUndoHistory();
        }
        UpdateState();
    }

    private void ResetUndoHistory()
    {
        if (!IsUndoEnabled) return;
        SetCurrentValue(IsUndoEnabledProperty, false);
        SetCurrentValue(IsUndoEnabledProperty, true);
    }

    private void UpdateState()
    {
        if (!_ready) return;
        SetValue(CharacterCountPropertyKey, Text?.Length ?? 0);
        SetValue(IsEmptyPropertyKey, string.IsNullOrEmpty(Text));
        SetValue(HasPendingChangesPropertyKey, IsTransactionalEdit &&
            !string.Equals(Text ?? string.Empty, _baseline, StringComparison.Ordinal));
        UpdateNumericState();
        CommandManager.InvalidateRequerySuggested();
    }

    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        base.OnTextChanged(e);

        UpdateState();

        ScheduleDebounce();
    }

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        if (SelectAllOnFocus && ReferenceEquals(e.NewFocus, this)) SelectAll();
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (SelectAllOnFocus && !IsKeyboardFocusWithin && e.OriginalSource is DependencyObject source &&
            !IsInsideButton(source))
        {
            if (Focus()) { SelectAll(); e.Handled = true; return; }
        }
        base.OnPreviewMouseLeftButtonDown(e);
    }

    private bool IsInsideButton(DependencyObject source)
    {
        for (DependencyObject? node = source; node != null && node != this;)
        {
            if (node is System.Windows.Controls.Primitives.ButtonBase) return true;
            node = node is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node);
        }
        return false;
    }

    #region Numeric editing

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
        if (!_ready || _numericSync || _synchronizing || InputMode == TextInputMode.Text) return;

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
        if (!IsEnabled || IsReadOnly || InputMode == TextInputMode.Text || (Minimum is decimal lower && Maximum is decimal upper && lower > upper)) return false;
        var parsed = TryNumber(Text ?? string.Empty, out var current);
        if (!parsed && !string.IsNullOrWhiteSpace(Text)) return false;
        try
        {
            var step = InputMode == TextInputMode.Integer ? Math.Max(1m, decimal.Truncate(Increment)) : Increment;
            next = parsed ? current + direction * step : 0m;
            if (Minimum is decimal min) next = Math.Max(min, next);
            if (Maximum is decimal max) next = Math.Min(max, next);
            if (InputMode == TextInputMode.Integer) next = decimal.Round(next, 0);
            else if (DecimalPlaces is int places) next = decimal.Round(next, places);
            return InRange(next) && HasPrecision(next) && (!parsed || next != current) &&
                (MaxLength == 0 || FormatNumber(next).Length <= MaxLength);
        }
        catch (OverflowException) { return false; }
    }

    public bool Spin(int direction)
    {
        if (direction != 1 && direction != -1 || !TrySpin(direction, out var next)) return false;
        BeginChange();
        try { SelectAll(); SelectedText = FormatNumber(next); }
        finally { EndChange(); }
        return true;
    }

    protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
    {
        if (AllowMouseWheel && IsKeyboardFocusWithin && e.Delta != 0 && Spin(Math.Sign(e.Delta)))
        { e.Handled = true; return; }
        base.OnPreviewMouseWheel(e);
    }

    #endregion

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

    private bool IsTransactionalEdit => EditMode is ModernTextEditMode.Deferred or ModernTextEditMode.Debounced;

    protected override void OnIsKeyboardFocusWithinChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnIsKeyboardFocusWithinChanged(e);
        if (_ready && CommitOnLostFocus && !IsKeyboardFocusWithin && CanConfirm) ConfirmEdit();
    }

    #endregion
}
