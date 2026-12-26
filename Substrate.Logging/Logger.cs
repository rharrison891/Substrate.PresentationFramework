using Microsoft.Extensions.Logging;
using System;

namespace Substrate.Logging
{
    /// <summary>Writes formatted entries to the shared log store.</summary>
    public sealed class Logger(
        string category,
        LogStore store) : ILogger
    {
        /// <inheritdoc/>
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        /// <inheritdoc/>
        public bool IsEnabled(LogLevel logLevel)
            => logLevel != LogLevel.None;

        /// <inheritdoc/>
        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            store.Publish(new LogEntry(
                DateTimeOffset.Now,
                logLevel,
                category,
                formatter(state, exception),
                exception));
        }
    }
}
