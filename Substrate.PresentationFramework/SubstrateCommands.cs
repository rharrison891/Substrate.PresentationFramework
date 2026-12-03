
using Substrate.Core;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Substrate.PresentationFramework;

#region Command Catalogue

public static class SubstrateCommands
{
    public static OpenUriCommand OpenUri { get; } = new();

    public static OpenFileCommand OpenFile { get; } = new();

    public static OpenFolderCommand OpenFolder { get; } = new();

    public static CopyToClipboardCommand CopyToClipboard { get; } = new();

    public static CloseWindowCommand CloseWindow { get; } = new();

    public static MinimizeWindowCommand MinimizeWindow { get; } = new();

    public static ToggleMaximizeCommand ToggleMaximize { get; } = new();

    public static ClearSelectionCommand ClearSelection { get; } = new();
}

#endregion

#region Shell Commands

/// <summary>
/// Opens an HTTP or HTTPS URI in the default browser.
/// </summary>
public sealed class OpenUriCommand : SubstrateCommand<string>
{
    public OpenUriCommand() : base(Open, IsValid)
    {
    }

    public static bool IsValid(string? uri)
    {
        return Uri.TryCreate(uri, UriKind.Absolute, out var result)
            && result.Scheme is "http" or "https";
    }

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
    public OpenFileCommand() : base(Open, IsValid)
    {
    }

    public static bool IsValid(string? path)
    {
        return File.Exists(path);
    }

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
    public OpenFolderCommand() : base(Open, IsValid)
    {
    }

    public static bool IsValid(string? path)
    {
        return Directory.Exists(path);
    }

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
    public CopyToClipboardCommand() : base(Copy, IsValid)
    {
    }

    public static bool IsValid(object? value)
    {
        return value is not null;
    }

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
    public CloseWindowCommand() : base(Close, IsValid)
    {
    }

    public static bool IsValid(Window? window)
    {
        return window is not null;
    }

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
    public MinimizeWindowCommand() : base(Minimize, IsValid)
    {
    }

    public static bool IsValid(Window? window)
    {
        return window is not null;
    }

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
    public ToggleMaximizeCommand() : base(Toggle, IsValid)
    {
    }

    public static bool IsValid(Window? window)
    {
        return window is not null
            && window.ResizeMode is ResizeMode.CanResize
                                 or ResizeMode.CanResizeWithGrip;
    }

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
    public ClearSelectionCommand() : base(Clear, IsValid)
    {
    }

    public static bool IsValid(Selector? selector)
    {
        return selector is not null;
    }

    public static void Clear(Selector? selector)
    {
        if (selector is not null)
            selector.SelectedIndex = -1;
    }
}

#endregion
