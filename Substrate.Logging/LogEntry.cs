using Microsoft.Extensions.Logging;
using System;

namespace Substrate.Logging
{
    /// <summary>Captures a formatted log message and its diagnostic context.</summary>
    public sealed class LogEntry(
        DateTimeOffset timestamp,
        LogLevel level,
        string category,
        string message,
        Exception? exception)
    {
        /// <summary>Gets the time recorded by the logger.</summary>
        public DateTimeOffset Timestamp { get; } = timestamp;

        /// <summary>Gets the severity of the entry.</summary>
        public LogLevel Level { get; } = level;

        /// <summary>Gets the originating logger category.</summary>
        public string Category { get; } = category;

        /// <summary>Gets the formatted message.</summary>
        public string Message { get; } = message;

        /// <summary>Gets the associated exception, if supplied.</summary>
        public Exception? Exception { get; } = exception;
    }
}
