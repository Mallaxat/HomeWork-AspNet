namespace asp_lesson_introduction.Loggers;

public class FileLoggerProvider(string filePath) : ILoggerProvider
{
    public void Dispose() {}

    public ILogger CreateLogger(string categoryName) => new FileLogger(filePath, categoryName);
}