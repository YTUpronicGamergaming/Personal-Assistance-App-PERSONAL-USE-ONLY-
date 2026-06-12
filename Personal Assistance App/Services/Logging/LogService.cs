using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Personal_Assistance_App.Services.Logging
{
    /// <summary>
    /// Logging service implementation with console and file output.
    /// Keeps in-memory log entries for debug UI display.
    /// Logs are saved to a 'logs' folder in the project directory.
    /// </summary>
    public class LogService : ILogService
    {
        private readonly List<LogEntry> _logs = new();
        private readonly string _logFilePath;
        private const int MaxInMemoryLogs = 1000;
        private const string DefaultCategory = "General";

        public LogService()
        {
            // Create logs folder in the project directory
            var projectLogsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");

            // Create directory if it doesn't exist
            if (!Directory.Exists(projectLogsDir))
            {
                try
                {
                    Directory.CreateDirectory(projectLogsDir);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to create logs directory: {ex.Message}");
                }
            }

            // Log file named with current date
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd");
            _logFilePath = Path.Combine(projectLogsDir, $"app-{timestamp}.log");

            LogInfo("=== App Started ===", "Logging");
            LogDebug($"Logs directory: {projectLogsDir}", "Logging");
        }

        public void LogInfo(string message, string? category = null)
        {
            Log(LogLevel.Info, message, category);
        }

        public void LogWarning(string message, string? category = null)
        {
            Log(LogLevel.Warning, message, category);
        }

        public void LogError(string message, Exception? ex = null, string? category = null)
        {
            var fullMessage = ex != null 
                ? $"{message}\n{ex.GetType().Name}: {ex.Message}\n{ex.StackTrace}"
                : message;
            Log(LogLevel.Error, fullMessage, category);
        }

        public void LogDebug(string message, string? category = null)
        {
            Log(LogLevel.Debug, message, category);
        }

        public IEnumerable<LogEntry> GetAllLogs() => _logs.AsReadOnly();

        public void ClearLogs()
        {
            _logs.Clear();
            LogInfo("=== Logs Cleared ===", "Logging");
        }

        private void Log(LogLevel level, string message, string? category)
        {
            category ??= DefaultCategory;
            var timestamp = DateTime.Now;
            var entry = new LogEntry(timestamp, level, category, message);

            // Add to in-memory collection
            lock (_logs)
            {
                _logs.Add(entry);

                // Keep max logs to avoid memory issues
                if (_logs.Count > MaxInMemoryLogs)
                {
                    _logs.RemoveRange(0, _logs.Count - MaxInMemoryLogs);
                }
            }

            // Write to console (debug output)
            var levelStr = level.ToString().ToUpper().PadRight(7);
            var consoleMessage = $"[{timestamp:yyyy-MM-dd HH:mm:ss.fff}] [{levelStr}] [{category}] {message}";
            Debug.WriteLine(consoleMessage);

            // Write to file asynchronously to avoid blocking
            _ = WriteToFileAsync(consoleMessage);
        }

        private async Task WriteToFileAsync(string message)
        {
            try
            {
                await File.AppendAllTextAsync(_logFilePath, message + Environment.NewLine);
            }
            catch
            {
                // Silently fail if file writing doesn't work (e.g., permissions)
            }
        }
    }
}
