using System;
using System.IO;
using System.Text;

namespace PPTTranslator.Infrastructure.Logging
{
    public class LoggerService
    {
        public string LogFilePath { get; }

        public LoggerService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var appFolder = Path.Combine(appData, "PPTTranslator");
            Directory.CreateDirectory(appFolder);
            LogFilePath = Path.Combine(appFolder, "translator.log");
        }

        public void LogInfo(string message)
        {
            Write("INFO", message);
        }

        public void LogError(string message, Exception exception)
        {
            var errorMessage = message + Environment.NewLine + exception;
            Write("ERROR", errorMessage);
        }

        private void Write(string level, string message)
        {
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";
            File.AppendAllText(LogFilePath, line + Environment.NewLine, Encoding.UTF8);
        }
    }
}
