using System;

namespace Personal_Assistance_App.Services.Logging
{
    /// <summary>
    /// Logging service for tracking application events and errors.
    /// Supports both console and file logging.
    /// </summary>
    public interface ILogService
    {
        void LogInfo(string message, string? category = null);
        void LogWarning(string message, string? category = null);
        void LogError(string message, Exception? ex = null, string? category = null);
        void LogDebug(string message, string? category = null);

        /// <summary>
        /// Get all logs as a list for display purposes (e.g., in debug UI).
        /// </summary>
        IEnumerable<LogEntry> GetAllLogs();

        /// <summary>
        /// Clear all in-memory logs.
        /// </summary>
        void ClearLogs();
    }

    public record LogEntry(
        DateTime Timestamp,
        LogLevel Level,
        string Category,
        string Message,
        Exception? Exception = null
    );

    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warning = 2,
        Error = 3
    }
}
