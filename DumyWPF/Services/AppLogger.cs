using System;
using System.IO;
using System.Text;

namespace DumyWPF.Services
{
    /// <summary>
    /// Простий файловий логер: один файл на день, формат
    /// 2026-12-03 15:42:10.123 [INFO ] Повідомлення
    /// Логер НІКОЛИ не кидає винятків: помилка запису в лог не повинна ламати застосунок.
    /// У логи не пишемо паролі, токени та інші секрети.
    /// </summary>
    public static class AppLogger
    {
        // Замок: логер можуть викликати з різних потоків (фонові збереження в БД)
        private static readonly object Sync = new();

        /// <summary>Папка логів. За замовчуванням: %LocalAppData%\Dumy\logs. Тести можуть підмінити.</summary>
        public static string LogDirectory { get; set; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Dumy", "logs");

        /// <summary>Шлях до сьогоднішнього файлу, наприклад ...\logs\dumy-2026-12-03.log</summary>
        public static string CurrentLogFile => Path.Combine(LogDirectory, $"dumy-{DateTime.Now:yyyy-MM-dd}.log");

        public static void Info(string message) => Write("INFO ", message);

        public static void Warn(string message) => Write("WARN ", message);

        /// <summary>Помилка з винятком: пишемо тип, повідомлення та stack trace.</summary>
        public static void Error(string message, Exception? ex = null)
        {
            var text = ex == null ? message : $"{message} | {ex.GetType().Name}: {ex.Message}{Environment.NewLine}{ex.StackTrace}";
            Write("ERROR", text);
        }

        private static void Write(string level, string message)
        {
            try
            {
                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}";
                lock (Sync)
                {
                    Directory.CreateDirectory(LogDirectory);                       // створить папку, якщо її немає
                    File.AppendAllText(CurrentLogFile, line, Encoding.UTF8);       // дописує в кінець файлу
                }
            }
            catch
            {
                // Навмисно ігноруємо: збій логування не має впливати на роботу застосунку
            }
        }
    }
}
