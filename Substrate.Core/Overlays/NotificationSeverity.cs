namespace Substrate.Core.Overlays;

/// <summary>Selects the visual emphasis of a notification.</summary>
public enum NotificationSeverity
{
    /// <summary>Uses neutral styling.</summary>
    None,
    /// <summary>Provides general information.</summary>
    Information,
    /// <summary>Reports a successful operation.</summary>
    Success,
    /// <summary>Draws attention to a potential problem.</summary>
    Warning,
    /// <summary>Reports a failure.</summary>
    Error
}
