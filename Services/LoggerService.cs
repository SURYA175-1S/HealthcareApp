
using System;
using System.IO;

namespace PerfintHealthcareApp.Services
{
    public static class LoggerService
    {
        private static readonly string LogFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        private static readonly string LogFile =
            Path.Combine(LogFolder, "application.log");

        public static void LogInformation(string message)
        {
            WriteLog("INFO", message);
        }

        public static void LogWarning(string message)
        {
            WriteLog("WARNING", message);
        }

        public static void LogError(string message, Exception? exception = null)
        {
            string details = exception == null
                ? message
                : message + Environment.NewLine + exception;

            WriteLog("ERROR", details);
        }

        private static void WriteLog(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(LogFolder);

                string logEntry =
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";

                File.AppendAllText(
                    LogFile,
                    logEntry + Environment.NewLine
                );
            }
            catch
            {
                // Logging failure must not crash the application.
            }
        }
    }
}
