using Microsoft.Extensions.Logging;
using System;

namespace Substrate.Logging
{
    public sealed class LogEntry(
        DateTimeOffset timestamp,
        LogLevel level,
        string category,
        string message,
        Exception? exception)
    {
        public DateTimeOffset Timestamp { get; } = timestamp;
        public LogLevel Level { get; } = level;
        public string Category { get; } = category;
        public string Message { get; } = message;
        public Exception? Exception { get; } = exception;
    }

}