using Substrate.Core;
using Substrate.PresentationFramework.Controls;
using Substrate.PresentationFramework.Properties;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Substrate.PresentationFramework.Controls;

/// <summary>
/// A template-driven clock control providing configurable
/// date and time displays with automatic time synchronisation.
/// </summary>
public class SubstrateClock : SubstrateControl
{
    private readonly DispatcherTimer _timer = new()
    {
        Interval = TimeSpan.FromSeconds(1)
    };

    #region Dependency Properties

    /// <summary>Identifies the <see cref="Date"/> dependency property.</summary>
    public static readonly DependencyProperty DateProperty =
        Property.Register<DateOnly, SubstrateClock>(
            callbacks: PropertyCallbacks.Changed);

    /// <summary>Identifies the <see cref="Time"/> dependency property.</summary>
    public static readonly DependencyProperty TimeProperty =
        Property.Register<DateTime, SubstrateClock>(
            callbacks: PropertyCallbacks.Changed);

    /// <summary>Identifies the <see cref="DateFormat"/> dependency property.</summary>
    public static readonly DependencyProperty DateFormatProperty =
        Property.Register<string, SubstrateClock>(
            "dd/MM/yyyy",
            callbacks: PropertyCallbacks.Changed);

    /// <summary>Identifies the <see cref="TimeFormat"/> dependency property.</summary>
    public static readonly DependencyProperty TimeFormatProperty =
        Property.Register<string, SubstrateClock>(
            "HH:mm:ss",
            callbacks: PropertyCallbacks.Changed);

    /// <summary>Identifies the <see cref="IsRunning"/> dependency property.</summary>
    public static readonly DependencyProperty IsRunningProperty =
        Property.Register<bool, SubstrateClock>(
            true,
            callbacks: PropertyCallbacks.Changed);

    /// <summary>Identifies the <see cref="LayoutOrientation"/> dependency property.</summary>
    public static readonly DependencyProperty LayoutOrientationProperty =
        Property.Register<Orientation, SubstrateClock>(
            Orientation.Horizontal);

    /// <summary>Identifies the <see cref="DateFontSize"/> dependency property.</summary>
    public static readonly DependencyProperty DateFontSizeProperty =
        Property.Register<double, SubstrateClock>(12d);

    /// <summary>Identifies the <see cref="TimeFontSize"/> dependency property.</summary>
    public static readonly DependencyProperty TimeFontSizeProperty =
        Property.Register<double, SubstrateClock>(12d);

    /// <summary>Identifies the <see cref="DateForeground"/> dependency property.</summary>
    public static readonly DependencyProperty DateForegroundProperty =
        Property.Register<Brush?, SubstrateClock>();

    /// <summary>Identifies the <see cref="TimeForeground"/> dependency property.</summary>
    public static readonly DependencyProperty TimeForegroundProperty =
        Property.Register<Brush?, SubstrateClock>();

    /// <summary>Identifies the <see cref="DateFontWeight"/> dependency property.</summary>
    public static readonly DependencyProperty DateFontWeightProperty =
        Property.Register<FontWeight, SubstrateClock>(
            FontWeights.Normal);

    /// <summary>Identifies the <see cref="TimeFontWeight"/> dependency property.</summary>
    public static readonly DependencyProperty TimeFontWeightProperty =
        Property.Register<FontWeight, SubstrateClock>(
            FontWeights.Normal);

    /// <summary>Identifies the <see cref="ShowDate"/> dependency property.</summary>
    public static readonly DependencyProperty ShowDateProperty =
        Property.Register<bool, SubstrateClock>(true);

    /// <summary>Identifies the <see cref="ShowTime"/> dependency property.</summary>
    public static readonly DependencyProperty ShowTimeProperty =
        Property.Register<bool, SubstrateClock>(true);

    /// <summary>Identifies the <see cref="TimeFirst"/> dependency property.</summary>
    public static readonly DependencyProperty TimeFirstProperty =
        Property.Register<bool, SubstrateClock>(false);

    /// <summary>Identifies the <see cref="Spacing"/> dependency property.</summary>
    public static readonly DependencyProperty SpacingProperty =
        Property.Register<double, SubstrateClock>(8d);

    #endregion

    #region Read-Only Dependency Properties

    private static readonly DependencyPropertyKey DateTextPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(DateText),
            typeof(string),
            typeof(SubstrateClock),
            new PropertyMetadata(string.Empty));

    /// <summary>Identifies the <see cref="DateText"/> dependency property.</summary>
    public static readonly DependencyProperty DateTextProperty =
        DateTextPropertyKey.DependencyProperty;

    private static readonly DependencyPropertyKey TimeTextPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(TimeText),
            typeof(string),
            typeof(SubstrateClock),
            new PropertyMetadata(string.Empty));

    /// <summary>Identifies the <see cref="TimeText"/> dependency property.</summary>
    public static readonly DependencyProperty TimeTextProperty =
        TimeTextPropertyKey.DependencyProperty;

    #endregion

    #region Time Properties

    /// <summary>Gets or sets the displayed calendar date.</summary>
    public DateOnly Date
    {
        get => Get<DateOnly>();
        set => Set(value);
    }

    /// <summary>Gets or sets the time used for the clock display.</summary>
    public DateTime Time
    {
        get => Get<DateTime>();
        set => Set(value);
    }

    /// <summary>Gets the date formatted using DateFormat.</summary>
    public string DateText =>
        (string)GetValue(DateTextProperty);

    /// <summary>Gets the time formatted using TimeFormat.</summary>
    public string TimeText =>
        (string)GetValue(TimeTextProperty);

    /// <summary>Controls whether the clock updates automatically.</summary>
    public bool IsRunning
    {
        get => Get<bool>();
        set => Set(value);
    }

    #endregion

    #region Formatting Properties

    /// <summary>Gets or sets the format string for the date.</summary>
    public string DateFormat
    {
        get => Get<string>();
        set => Set(value);
    }

    /// <summary>Gets or sets the format string for the time.</summary>
    public string TimeFormat
    {
        get => Get<string>();
        set => Set(value);
    }

    /// <summary>Gets or sets the font size for the date.</summary>
    public double DateFontSize
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary>Gets or sets the font size for the time.</summary>
    public double TimeFontSize
    {
        get => Get<double>();
        set => Set(value);
    }

    /// <summary>Gets or sets the text brush for the date.</summary>
    public Brush? DateForeground
    {
        get => Get<Brush?>();
        set => Set(value);
    }

    /// <summary>Gets or sets the text brush for the time.</summary>
    public Brush? TimeForeground
    {
        get => Get<Brush?>();
        set => Set(value);
    }

    /// <summary>Gets or sets the font weight for the date.</summary>
    public FontWeight DateFontWeight
    {
        get => Get<FontWeight>();
        set => Set(value);
    }

    /// <summary>Gets or sets the font weight for the time.</summary>
    public FontWeight TimeFontWeight
    {
        get => Get<FontWeight>();
        set => Set(value);
    }

    #endregion

    #region Layout Properties

    /// <summary>Arranges the date and time horizontally or vertically.</summary>
    public Orientation LayoutOrientation
    {
        get => Get<Orientation>();
        set => Set(value);
    }

    /// <summary>Controls whether the date is visible.</summary>
    public bool ShowDate
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Controls whether the time is visible.</summary>
    public bool ShowTime
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Places the time before the date when enabled.</summary>
    public bool TimeFirst
    {
        get => Get<bool>();
        set => Set(value);
    }

    /// <summary>Gets or sets the gap between the date and time.</summary>
    public double Spacing
    {
        get => Get<double>();
        set => Set(value);
    }

    #endregion

    #region Constructor

    static SubstrateClock()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SubstrateClock),
            new FrameworkPropertyMetadata(typeof(SubstrateClock)));
    }

    /// <summary>Initializes the clock and its timer.</summary>
    public SubstrateClock()
    {
        _timer.Tick += OnTimerTick;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

        SynchronizeTime();
    }

    #endregion

    #region Property Callbacks

    private void OnIsRunningChanged(bool oldValue, bool newValue)
    {
        UpdateTimerState();
    }

    private void OnDateChanged(DateOnly oldValue, DateOnly newValue) => UpdateDateText();

    private void OnTimeChanged(DateTime oldValue, DateTime newValue) => UpdateTimeText();

    private void OnDateFormatChanged(string oldValue, string newValue) => UpdateDateText();

    private void OnTimeFormatChanged(string oldValue, string newValue) => UpdateTimeText();

    #endregion

    #region Event Handlers

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        UpdateTimerState();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _timer.Stop();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        SynchronizeTime();
    }

    #endregion

    #region Clock Control

    /// <summary>
    /// Starts or resumes the clock.
    /// </summary>
    public void Start()
    {
        SetCurrentValue(IsRunningProperty, true);
    }

    /// <summary>
    /// Stops the clock, retaining the displayed date and time.
    /// </summary>
    public void Stop()
    {
        SetCurrentValue(IsRunningProperty, false);
    }

    /// <summary>
    /// Synchronises the displayed date and time with the system
    /// clock and aligns the next timer tick to a second boundary.
    /// </summary>
    public void SynchronizeTime()
    {
        var now = DateTime.Now;

        SetCurrentValue(TimeProperty, now);

        SetCurrentValue(
            DateProperty,
            DateOnly.FromDateTime(now));

        var remainingTicks = TimeSpan.TicksPerSecond
            - (DateTime.Now.Ticks % TimeSpan.TicksPerSecond);

        _timer.Interval = TimeSpan.FromTicks(remainingTicks);
    }

    #endregion

    #region Timer and Display Updates

    private void UpdateTimerState()
    {
        if (IsRunning && IsLoaded && !System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
        {
            SynchronizeTime();
            _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }

    private void UpdateDateText() =>
        SetValue(DateTextPropertyKey, FormatValue(Date, DateFormat, CultureInfo.CurrentCulture));

    private void UpdateTimeText() =>
        SetValue(TimeTextPropertyKey, FormatValue(Time, TimeFormat, CultureInfo.CurrentCulture));

    private static string FormatValue(
        IFormattable value,
        string? format,
        CultureInfo culture)
    {
        try
        {
            return value.ToString(format, culture);
        }
        catch (FormatException)
        {
            return value.ToString(null, culture);
        }
    }

    #endregion
}
