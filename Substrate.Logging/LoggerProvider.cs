using Microsoft.Extensions.Logging;

namespace Substrate.Logging
{
    public sealed class LoggerProvider(LogStore store)
        : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName)
            => new Logger(categoryName, store);

        public void Dispose() { }
    }

}