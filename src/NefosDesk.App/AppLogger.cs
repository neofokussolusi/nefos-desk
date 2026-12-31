using System.Diagnostics;
using System.IO;
using System.Text;

namespace NefosDesk.App;

public static class AppLogger
{
    public static string LogDirectory =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NefosDesk",
            "Logs");

    public static string CurrentLogFile =>
        Path.Combine(LogDirectory, $"nefos-desk-{DateTime.Now:yyyyMMdd}.log");

    public static void Info(string context, string message)
        => Write("INFO", context, message, null);

    public static void Error(string context, string message, Exception? ex = null)
        => Write("ERROR", context, message, ex);

    private static void Write(string level, string context, string message, Exception? ex)
    {
        try
        {
            Directory.CreateDirectory(LogDirectory);

            var sb = new StringBuilder();
            sb.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] [{context}] {message}");
            if (ex is not null)
            {
                sb.AppendLine($"  Exception: {ex.GetType().FullName}: {ex.Message}");
                if (ex.InnerException is not null)
                    sb.AppendLine($"  Inner: {ex.InnerException.GetType().FullName}: {ex.InnerException.Message}");
                if (!string.IsNullOrWhiteSpace(ex.StackTrace))
                    sb.AppendLine($"  StackTrace: {ex.StackTrace}");
            }

            var line = sb.ToString();
            Debug.Write(line);
            File.AppendAllText(CurrentLogFile, line, Encoding.UTF8);
        }
        catch
        {
            // Jangan sampai kegagalan tulis log menimpa alur aplikasi.
        }
    }
}