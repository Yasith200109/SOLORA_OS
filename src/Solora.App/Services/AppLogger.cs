using System.Globalization;

namespace Solora.App.Services;

/// <summary>
/// Minimal, dependency-free application logger. Logs remain on the local device.
/// No file names, clipboard contents, or other personal content are recorded.
/// </summary>
internal static class AppLogger
{
    private static readonly object SyncRoot = new();
    private static string? _logFilePath;

    public static void Initialize()
    {
        try
        {
            var logDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SOLORA",
                "Logs");

            Directory.CreateDirectory(logDirectory);
            _logFilePath = Path.Combine(logDirectory, "solora.log");
            Info("SOLORA process started.");
        }
        catch
        {
            // Logging is best-effort and must never prevent the application from starting.
        }
    }

    public static void Info(string message) => Write("INFO", message, null);

    public static void Warning(string message, Exception? exception = null) =>
        Write("WARN", message, exception);

    public static void Error(string message, Exception? exception = null) =>
        Write("ERROR", message, exception);

    private static void Write(string level, string message, Exception? exception)
    {
        try
        {
            lock (SyncRoot)
            {
                if (string.IsNullOrWhiteSpace(_logFilePath))
                {
                    var directory = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "SOLORA",
                        "Logs");

                    Directory.CreateDirectory(directory);
                    _logFilePath = Path.Combine(directory, "solora.log");
                }

                var fileInfo = new FileInfo(_logFilePath);
                if (fileInfo.Exists && fileInfo.Length > 1_000_000)
                {
                    File.Move(_logFilePath, _logFilePath + ".1", overwrite: true);
                }

                var timestamp = DateTimeOffset.Now.ToString("O", CultureInfo.InvariantCulture);
                var entry = timestamp + " [" + level + "] " + message;

                if (exception is not null)
                {
                    entry += Environment.NewLine + exception;
                }

                File.AppendAllText(_logFilePath, entry + Environment.NewLine);
            }
        }
        catch
        {
            // A logging failure must never take down the desktop shell.
        }
    }
}
