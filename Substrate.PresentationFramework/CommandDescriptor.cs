using Substrate.PresentationFramework.Icons;
using System.Windows.Input;

namespace Substrate.PresentationFramework;

public record CommandDescriptor(
    string Text,
    IconDescriptor Icon,
    ICommand Command,
    object? Parameter = null);