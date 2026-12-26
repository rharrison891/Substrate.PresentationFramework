using System.ComponentModel;
using System.Windows.Input;

namespace Substrate.Core;

/// <summary>
/// Represents an awaitable command supporting execution state
/// and cooperative cancellation.
/// </summary>
public class AsyncSubstrateCommand<T> :
    ICommand,
    INotifyPropertyChanged
{
    private readonly Func<T?, CancellationToken, Task> _execute;
    private readonly Predicate<T?>? _canExecute;

    private CancellationTokenSource? _cancellationSource;

    #region Constructors

    /// <summary>Creates a typed command that passes a cancellation token to the operation.</summary>
    public AsyncSubstrateCommand(
        Func<T?, CancellationToken, Task> execute,
        Predicate<T?>? canExecute = null)
    {
        ArgumentNullException.ThrowIfNull(execute);

        _execute = execute;
        _canExecute = canExecute;
    }

    /// <summary>Creates a typed command whose operation takes only the command parameter.</summary>
    public AsyncSubstrateCommand(
        Func<T?, Task> execute,
        Predicate<T?>? canExecute = null)
        : this((parameter, _) => execute(parameter), canExecute)
    {
        ArgumentNullException.ThrowIfNull(execute);
    }

    #endregion

    /// <summary>Indicates whether an operation is in progress.</summary>
    public bool IsExecuting => Volatile.Read(ref _cancellationSource) is not null;

    /// <summary>Indicates whether cancellation can still be requested.</summary>
    public bool CanCancel =>
        Volatile.Read(ref _cancellationSource) is
        {
            IsCancellationRequested: false
        };

    /// <inheritdoc/>
    public event EventHandler? CanExecuteChanged;

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Receives faults from ICommand.Execute. Without a subscriber, the fault propagates on the captured context.</summary>
    public event EventHandler<Exception>? ExecutionFailed;

    #region ICommand

    /// <inheritdoc/>
    public bool CanExecute(object? parameter)
    {
        return !IsExecuting
            && TryGetParameter(parameter, out var value)
            && (_canExecute?.Invoke(value) ?? true);
    }

    /// <inheritdoc/>
    public async void Execute(object? parameter)
    {
        try
        {
            await ExecuteAsync(parameter);
        }
        catch (Exception exception)
        {
            var failed = ExecutionFailed;
            if (failed is null)
                throw;

            failed.Invoke(this, exception);
        }
    }

    #endregion

    #region Execution

    /// <summary>Runs one operation and propagates faults to the caller. Invalid, disabled and overlapping calls return without queuing.</summary>
    public async Task ExecuteAsync(object? parameter = null)
    {
        if (!CanExecute(parameter)
            || !TryGetParameter(parameter, out var value))
        {
            return;
        }

        using var source = new CancellationTokenSource();

        // Two callers can both pass CanExecute before either claims the command.
        if (Interlocked.CompareExchange(ref _cancellationSource, source, null) is not null)
            return;

        try
        {
            NotifyExecutionStateChanged();

            await _execute(value, source.Token);
        }
        catch (OperationCanceledException)
            when (source.IsCancellationRequested)
        {
            // Cooperative cancellation.
        }
        finally
        {
            Interlocked.Exchange(ref _cancellationSource, null);

            NotifyExecutionStateChanged();
        }
    }

    /// <summary>Requests cooperative cancellation of the current operation.</summary>
    public void Cancel()
    {
        var source = Volatile.Read(ref _cancellationSource);
        if (source is null || source.IsCancellationRequested)
            return;
        try
        { source.Cancel(); }
        catch (ObjectDisposedException) when (source != Volatile.Read(ref _cancellationSource))
        {
            // Execution finished between reading its source and requesting cancellation.
            return;
        }

        OnPropertyChanged(nameof(CanCancel));
    }

    #endregion

    #region Notifications

    /// <summary>Asks command sources to re-evaluate availability.</summary>
    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    private void NotifyExecutionStateChanged()
    {
        OnPropertyChanged(nameof(IsExecuting));
        OnPropertyChanged(nameof(CanCancel));

        RaiseCanExecuteChanged();
    }

    /// <summary>Raises the property change notification for the supplied name.</summary>
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    #endregion

    #region Helpers

    private static bool TryGetParameter(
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
/// Represents an awaitable command with an optional object parameter.
/// </summary>
public class AsyncSubstrateCommand : AsyncSubstrateCommand<object>
{
    /// <summary>Creates a cancellable command accepting an optional object parameter.</summary>
    public AsyncSubstrateCommand(
        Func<object?, CancellationToken, Task> execute,
        Predicate<object?>? canExecute = null)
        : base(execute, canExecute)
    {
    }

    /// <summary>Creates an asynchronous command accepting an optional object parameter.</summary>
    public AsyncSubstrateCommand(
        Func<object?, Task> execute,
        Predicate<object?>? canExecute = null)
        : base(execute, canExecute)
    {
    }

    /// <summary>Creates an asynchronous command that ignores the command parameter.</summary>
    public AsyncSubstrateCommand(
        Func<Task> execute,
        Func<bool>? canExecute = null)
        : base(
            (_, _) => execute(),
            canExecute is null ? null : _ => canExecute())
    {
        ArgumentNullException.ThrowIfNull(execute);
    }
}
