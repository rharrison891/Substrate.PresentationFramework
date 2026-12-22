using Substrate.Core.Overlays;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Substrate.PresentationFramework.Controls;

public class SubstrateToastHost : StackPanel
{
    #region Fields

    private static readonly DependencyPropertyDescriptor IsOpenDescriptor =
        DependencyPropertyDescriptor.FromProperty(
            SubstrateInfoBar.IsOpenProperty,
            typeof(SubstrateInfoBar))!;

    private readonly Dictionary<SubstrateInfoBar, Action>
        _dismissals = [];

    #endregion

    #region Constructors

    public SubstrateToastHost()
    {
        Orientation = Orientation.Vertical;

        Unloaded += (_, _) => Clear();
    }

    #endregion

    #region Methods

    public void Show(
        string message,
        NotificationSeverity severity = NotificationSeverity.Information,
        string title = "",
        TimeSpan? duration = null)
    {
        Dispatcher.VerifyAccess();

        var lifetime = duration ?? TimeSpan.FromSeconds(4);

        if (lifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration));

        var toast = new SubstrateInfoBar
        {
            Title = title,
            Content = message,
            Severity = severity,
            CanClose = true,
            IsOpen = true,
            Margin = new Thickness(0, 4, 0, 0)
        };

        var timer = new DispatcherTimer
        {
            Interval = lifetime
        };

        void OnIsOpenChanged(object? sender, EventArgs e)
        {
            if (!toast.IsOpen)
                RemoveToast();
        }

        void RemoveToast()
        {
            timer.Stop();

            IsOpenDescriptor.RemoveValueChanged(
                toast, OnIsOpenChanged);

            _dismissals.Remove(toast);

            Children.Remove(toast);
        }

        IsOpenDescriptor.AddValueChanged(
            toast, OnIsOpenChanged);

        _dismissals.Add(toast, RemoveToast);

        timer.Tick += (_, _) =>
            toast.SetCurrentValue(
                SubstrateInfoBar.IsOpenProperty, false);

        Children.Add(toast);

        timer.Start();
    }

    public void Clear()
    {
        foreach (var dismiss in _dismissals.Values.ToArray())
            dismiss();
    }

    #endregion
}