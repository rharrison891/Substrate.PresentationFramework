namespace Substrate.Core;
/// <summary>Opt-in callbacks resolved once at registration.</summary>
[Flags]
public enum PropertyCallbacks { None = 0, Changing = 1, Changed = 2, Coerce = 4, Validate = 8 }
