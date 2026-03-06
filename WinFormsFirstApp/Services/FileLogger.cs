using System.Diagnostics;
using System.Text;

namespace WinFormsFirstApp.Services
{
    public sealed class FileLogger : ILogger
    {
        private readonly string _filePath;
        private readonly object _lock = new();

        public FileLogger()
        {
            _filePath = Config.LogFilePath;

            var logDir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(logDir) && !Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
            }
        }

        public void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        public void LogError(string message, Exception? ex = null)
        {
            var sb = new StringBuilder(message);
            if (ex != null)
            {
                sb.AppendLine();
                sb.Append(ex);
            }
            WriteLog("ERROR", sb.ToString());
        }

        private void WriteLog(string level, string message)
        {
            try
            {
                lock (_lock)
                {
                    File.AppendAllText(_filePath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to write log: {ex.Message}");
            }
        }
    }
}
