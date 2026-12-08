using System.Collections.Concurrent;

namespace Rev_Demo.Logging
{
    public sealed class FileLoggerOptions
    {
        public string FolderPath { get; set; } = "Logs";
        public string FilePrefix { get; set; } = "log-";
    }

    public sealed class FileLoggerProvider : ILoggerProvider
    {
        private readonly FileLoggerOptions _options;
        private readonly ConcurrentDictionary<string, FileLogger> _loggers = new(StringComparer.OrdinalIgnoreCase);
        private readonly object _writeLock = new();

        public FileLoggerProvider(FileLoggerOptions options)
        {
            _options = options;
            Directory.CreateDirectory(_options.FolderPath); // Creates "Logs" folder automatically
        }

        public ILogger CreateLogger(string categoryName)
        {
            return _loggers.GetOrAdd(categoryName, name => new FileLogger(name, _options, _writeLock));
        }

        public void Dispose()
        {
            _loggers.Clear();
        }
    }

    public sealed class FileLogger : ILogger
    {
        private readonly string _categoryName;
        private readonly FileLoggerOptions _options;
        private readonly object _writeLock;

        public FileLogger(string categoryName, FileLoggerOptions options, object writeLock)
        {
            _categoryName = categoryName;
            _options = options;
            _writeLock = writeLock;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var message = formatter(state, exception);
            if (string.IsNullOrWhiteSpace(message) && exception == null)
                return;

            var logRecord = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{logLevel}] [{_categoryName}] {message}";

            if (exception != null)
            {
                logRecord += $"{Environment.NewLine}{exception}";
            }

            // Daily rolling file: Logs/log-2026-12-08.txt
            var fileName = $"{_options.FilePrefix}{DateTime.Now:yyyy-MM-dd}.txt";
            var fullPath = Path.Combine(_options.FolderPath, fileName);

            lock (_writeLock)
            {
                File.AppendAllText(fullPath, logRecord + Environment.NewLine);
            }
        }
    }
}
