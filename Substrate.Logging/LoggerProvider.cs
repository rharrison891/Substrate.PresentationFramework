using Microsoft.Extensions.Logging;

namespace Substrate.Logging
{
    /// <summary>Creates category loggers backed by a common store.</summary>
    public sealed class LoggerProvider(LogStore store)
        : ILoggerProvider
    {
        /// <inheritdoc/>
        public ILogger CreateLogger(string categoryName)
            => new Logger(categoryName, store);

        /// <inheritdoc/>
        public void Dispose() { }
    }
}
