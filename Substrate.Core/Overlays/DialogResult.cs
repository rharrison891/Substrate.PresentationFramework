namespace Substrate.Core.Overlays;

/// <summary>Identifies how a dialog ended.</summary>
public enum DialogResult
{
    /// <summary>No choice was made.</summary>
    None,
    /// <summary>The user accepted the dialog.</summary>
    OK,
    /// <summary>The dialog was cancelled.</summary>
    Cancel,
    /// <summary>The user answered yes.</summary>
    Yes,
    /// <summary>The user answered no.</summary>
    No,
}
