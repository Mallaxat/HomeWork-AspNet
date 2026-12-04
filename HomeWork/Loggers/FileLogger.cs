namespace asp_lesson_introduction.Loggers;

public class FileLogger(string filePath, string categoryName) : ILogger, IDisposable
{
    private static readonly object _lock = new();
    
    public IDisposable BeginScope<TState>(TState state) where TState : notnull => this;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel, EventId eventId, TState state,
        Exception? exception, Func<TState, Exception?, string> formatter
    ) {
        var message = formatter(state, exception);

        if (exception is not null)
        {
            message += $"{Environment.NewLine}{exception}";
        }

        lock (_lock)
        {
            File.AppendAllText(filePath, $"[{logLevel}] {categoryName}: {message}{Environment.NewLine}");
        }
    }

    public void Dispose() {}
}