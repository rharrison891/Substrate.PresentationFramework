using Microsoft.Extensions.Logging;
using System;

namespace Substrate.Logging
{
    public sealed class Logger(
        string category,
        LogStore store) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel)
            => logLevel != LogLevel.None;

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