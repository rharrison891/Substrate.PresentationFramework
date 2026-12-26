namespace Substrate.Core;

/// <summary>Selects callbacks to resolve at property registration.</summary>
[Flags]
public enum PropertyCallbacks
{
    /// <summary>Registers no callbacks.</summary>
    None = 0,
    /// <summary>Invokes a callback before a value changes in Core.</summary>
    Changing = 1,
    /// <summary>Invokes a callback after a value changes.</summary>
    Changed = 2,
    /// <summary>Adjusts the proposed value.</summary>
    Coerce = 4,
    /// <summary>Checks whether a value is acceptable.</summary>
    Validate = 8,
}
