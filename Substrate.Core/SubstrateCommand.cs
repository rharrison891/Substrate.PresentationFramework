using System.Windows.Input;

namespace Substrate.Core;

/// <summary>
/// Represents a synchronous command with a strongly typed parameter.
/// </summary>
public class SubstrateCommand<T> : ICommand
{
    private readonly Action<T?> _execute;
    private readonly Predicate<T?>? _canExecute;

    public SubstrateCommand(
        Action<T?> execute,
        Predicate<T?>? canExecute = null)
    {
        ArgumentNullException.ThrowIfNull(execute);

        _execute = execute;
        _canExecute = canExecute;
    }

    #region ICommand

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return TryGetParameter(parameter, out var value)
            && (_canExecute?.Invoke(value) ?? true);
    }

    public void Execute(object? parameter)
    {
        if (TryGetParameter(parameter, out var value)
            && (_canExecute?.Invoke(value) ?? true))
        {
            _execute(value);
        }
    }

    #endregion

    #region Helpers

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    protected static bool TryGetParameter(
        object? parameter,
        out T? value)
    {
        if (parameter is T typed)
        {
            value = typed;
            return true;
        }

        value = default;

        return parameter is null && default(T) is null;
    }

    #endregion
}

/// <summary>
/// Represents a synchronous command with an optional object parameter.
/// </summary>
public class SubstrateCommand : SubstrateCommand<object>
{
    public SubstrateCommand(
        Action<object?> execute,
        Predicate<object?>? canExecute = null)
        : base(execute, canExecute)
    {
    }

    public SubstrateCommand(
        Action execute,
        Func<bool>? canExecute = null)
        : base(
            _ => execute(),
            canExecute is null ? null : _ => canExecute())
    {
        ArgumentNullException.ThrowIfNull(execute);
    }
}
