using Substrate.PresentationFramework.Icons;
using System.Windows.Input;

namespace Substrate.PresentationFramework;

/// <summary>Combines a command and its argument with a caption and icon.</summary>
/// <param name="Text">Caption for the command.</param>
/// <param name="Icon">Glyph displayed beside the caption.</param>
/// <param name="Command">Action invoked by the command source.</param>
/// <param name="Parameter">Optional argument passed to the command.</param>
public record CommandDescriptor(
    string Text,
    IconDescriptor Icon,
    ICommand Command,
    object? Parameter = null);
