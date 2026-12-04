using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace TaskManager.UI.Services;

/// <summary>
/// Простой файловый логгер ошибок.
/// Пишет ежедневные файлы errors-YYYY-MM-DD.log в корень решения.
/// </summary>
public class ErrorLogger
{
    /// <summary>Объект блокировки, защищающий запись из нескольких потоков.</summary>
    private static readonly object _lock = new();

    /// <summary>Каталог, в который сохраняются файлы логов.</summary>
    private readonly string _logsDirectory;

    /// <summary>Создаёт логгер и определяет каталог для файлов логов.</summary>
    public ErrorLogger()
    {
        _logsDirectory = FindProjectRoot();
    }

    /// <summary>Записывает информацию об исключении в ежедневный файл лога.</summary>
    /// <param name="exception">Пойманное исключение.</param>
    /// <param name="context">Строка с контекстом операции (что выполнялось).</param>
    public void LogError(Exception exception, string context)
    {
        try
        {
            lock (_lock)
            {
                string fileName = $"errors-{DateTime.Now:yyyy-MM-dd}.log";
                string filePath = Path.Combine(_logsDirectory, fileName);

                string logEntry =
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n" +
                    $"Context: {context}\n" +
                    $"Exception: {exception}\n" +
                    $"{new string('-', 80)}\n";

                File.AppendAllText(filePath, logEntry, Encoding.UTF8);
            }
        }
        catch (Exception loggingException)
        {
            Debug.WriteLine($"Failed to write log: {loggingException}");
        }
    }

    /// <summary>Ищет корень решения по наличию файла *.sln, поднимаясь по родительским каталогам.</summary>
    private static string FindProjectRoot()
    {
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            // Ищем корень решения по файлу .sln
            if (directory.GetFiles("*.sln").Length > 0)
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        // Если решение не найдено, используем текущую директорию.
        return Directory.GetCurrentDirectory();
    }
}