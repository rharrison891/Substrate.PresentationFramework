using System;
using System.Collections.Generic;

namespace Substrate.Logging
{
    /// <summary>Thread-safe in-memory history shared by application loggers and diagnostic views.</summary>
    public sealed class LogStore
    {
        private readonly List<LogEntry> _logEntries = new();
        private readonly object _lock = new();

        /// <summary>Raised on the publishing thread after an entry is stored.</summary>
        public event Action<LogEntry>? EntryPublished;

        /// <summary>Returns a snapshot in publication order.</summary>
        public IReadOnlyList<LogEntry> LogEntries
        {
            get
            {
                lock (_lock)
                {
                    return _logEntries.ToArray();
                }
            }
        }

        /// <summary>Appends an entry before notifying subscribers outside the collection lock.</summary>
        public void Publish(LogEntry entry)
        {
            lock (_lock)
            {
                _logEntries.Add(entry);
            }

            EntryPublished?.Invoke(entry);
        }

        /// <summary>Removes all stored entries without disconnecting subscribers.</summary>
        public void Clear()
        {
            lock (_lock)
            {
                _logEntries.Clear();
            }
        }
    }
}
