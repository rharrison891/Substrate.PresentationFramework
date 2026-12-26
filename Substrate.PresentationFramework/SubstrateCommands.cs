
using Substrate.Core;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Substrate.PresentationFramework;

#region Command Catalogue

/// <summary>Provides shared commands for shell, clipboard, window and selection operations.</summary>
public static class SubstrateCommands
{
    /// <summary>Gets the shared command to open a web address.</summary>
    public static OpenUriCommand OpenUri { get; } = new();

    /// <summary>Gets the shared command to open a file.</summary>
    public static OpenFileCommand OpenFile { get; } = new();

    /// <summary>Gets the shared command to open a folder.</summary>
    public static OpenFolderCommand OpenFolder { get; } = new();

    /// <summary>Gets the shared command to copy text to the clipboard.</summary>
    public static CopyToClipboardCommand CopyToClipboard { get; } = new();

    /// <summary>Gets the shared command to close a window.</summary>
    public static CloseWindowCommand CloseWindow { get; } = new();

    /// <summary>Gets the shared command to minimize a window.</summary>
    public static MinimizeWindowCommand MinimizeWindow { get; } = new();

    /// <summary>Gets the shared command to toggle window maximization.</summary>
    public static ToggleMaximizeCommand ToggleMaximize { get; } = new();

    /// <summary>Gets the shared command to clear a selection.</summary>
    public static ClearSelectionCommand ClearSelection { get; } = new();
}

#endregion

#region Shell Commands

/// <summary>
/// Opens an HTTP or HTTPS URI in the default browser.
/// </summary>
public sealed class OpenUriCommand : SubstrateCommand<string>
{
    /// <summary>Creates a command to open a web address.</summary>
    public OpenUriCommand() : base(Open, IsValid)
    {
    }

    /// <summary>Checks whether the address is an absolute HTTP or HTTPS URI.</summary>
    public static bool IsValid(string? uri)
    {
        return Uri.TryCreate(uri, UriKind.Absolute, out var result)
            && result.Scheme is "http" or "https";
    }

    /// <summary>Opens the web address in the default browser.</summary>
    public static void Open(string? uri)
    {
        if (!IsValid(uri))
            return;

        Process.Start(new ProcessStartInfo
        {
            FileName = uri!,
            UseShellExecute = true
        });
    }
}

/// <summary>
/// Opens an existing file using its associated application.
/// </summary>
public sealed class OpenFileCommand : SubstrateCommand<string>
{
    /// <summary>Creates a command to open a file.</summary>
    public OpenFileCommand() : base(Open, IsValid)
    {
    }

    /// <summary>Checks whether the file exists.</summary>
    public static bool IsValid(string? path)
    {
        return File.Exists(path);
    }

    /// <summary>Opens the file with its associated application.</summary>
    public static void Open(string? path)
    {
        if (!IsValid(path))
            return;

        Process.Start(new ProcessStartInfo
        {
            FileName = Path.GetFullPath(path!),
            UseShellExecute = true
        });
    }
}

/// <summary>
/// Opens an existing directory in the system file explorer.
/// </summary>
public sealed class OpenFolderCommand : SubstrateCommand<string>
{
    /// <summary>Creates a command to open a folder.</summary>
    public OpenFolderCommand() : base(Open, IsValid)
    {
    }

    /// <summary>Checks whether the directory exists.</summary>
    public static bool IsValid(string? path)
    {
        return Directory.Exists(path);
    }

    /// <summary>Opens the directory in the file explorer.</summary>
    public static void Open(string? path)
    {
        if (!IsValid(path))
            return;

        Process.Start(new ProcessStartInfo
        {
            FileName = Path.GetFullPath(path!),
            UseShellExecute = true
        });
    }
}

#endregion

#region Clipboard Commands

/// <summary>
/// Copies the string representation of an object to the clipboard.
/// </summary>
public sealed class CopyToClipboardCommand : SubstrateCommand<object>
{
    /// <summary>Creates a command to copy text to the clipboard.</summary>
    public CopyToClipboardCommand() : base(Copy, IsValid)
    {
    }

    /// <summary>Checks whether a non-null value was supplied.</summary>
    public static bool IsValid(object? value)
    {
        return value is not null;
    }

    /// <summary>Copies the value to the clipboard if its string representation is nonempty.</summary>
    public static void Copy(object? value)
    {
        if (value?.ToString() is { Length: > 0 } text)
            Clipboard.SetText(text);
    }
}

#endregion

#region Window Commands

/// <summary>
/// Closes the specified window.
/// </summary>
public sealed class CloseWindowCommand : SubstrateCommand<Window>
{
    /// <summary>Creates a command to close a window.</summary>
    public CloseWindowCommand() : base(Close, IsValid)
    {
    }

    /// <summary>Checks whether a window was supplied.</summary>
    public static bool IsValid(Window? window)
    {
        return window is not null;
    }

    /// <summary>Closes the supplied window.</summary>
    public static void Close(Window? window)
    {
        window?.Close();
    }
}

/// <summary>
/// Minimizes the specified window.
/// </summary>
public sealed class MinimizeWindowCommand : SubstrateCommand<Window>
{
    /// <summary>Creates a command to minimize a window.</summary>
    public MinimizeWindowCommand() : base(Minimize, IsValid)
    {
    }

    /// <summary>Checks whether a window was supplied.</summary>
    public static bool IsValid(Window? window)
    {
        return window is not null;
    }

    /// <summary>Minimizes the supplied window.</summary>
    public static void Minimize(Window? window)
    {
        if (window is not null)
            window.WindowState = WindowState.Minimized;
    }
}

/// <summary>
/// Toggles the specified window between normal and maximized states.
/// </summary>
public sealed class ToggleMaximizeCommand : SubstrateCommand<Window>
{
    /// <summary>Creates a command to toggle window maximization.</summary>
    public ToggleMaximizeCommand() : base(Toggle, IsValid)
    {
    }

    /// <summary>Checks whether the window supports this state change.</summary>
    public static bool IsValid(Window? window)
    {
        return window is not null
            && window.ResizeMode is ResizeMode.CanResize
                                 or ResizeMode.CanResizeWithGrip;
    }

    /// <summary>Switches between maximized and normal window states.</summary>
    public static void Toggle(Window? window)
    {
        if (!IsValid(window))
            return;

        window!.WindowState =
            window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
    }
}

#endregion

#region Selection Commands

/// <summary>
/// Clears the selection of the specified selector.
/// </summary>
public sealed class ClearSelectionCommand : SubstrateCommand<Selector>
{
    /// <summary>Creates a command to clear a selection.</summary>
    public ClearSelectionCommand() : base(Clear, IsValid)
    {
    }

    /// <summary>Checks whether a selector was supplied.</summary>
    public static bool IsValid(Selector? selector)
    {
        return selector is not null;
    }

    /// <summary>Removes the current selection.</summary>
    public static void Clear(Selector? selector)
    {
        if (selector is not null)
            selector.SelectedIndex = -1;
    }
}

#endregion
