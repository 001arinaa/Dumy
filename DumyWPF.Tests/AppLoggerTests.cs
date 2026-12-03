using System.IO;
using DumyWPF.Services;

namespace DumyWPF.Tests
{
    // Тести логера. Колекція "Database" використовується лише щоб не йти паралельно
    // (AppLogger.LogDirectory спільна статична змінна).
    [Collection("Database")]
    public class AppLoggerTests : IDisposable
    {
        private readonly string _dir;
        private readonly string _oldDir;

        public AppLoggerTests()
        {
            _oldDir = AppLogger.LogDirectory;
            _dir = Path.Combine(Path.GetTempPath(), "dumy-log-test-" + Guid.NewGuid().ToString("N"));
            AppLogger.LogDirectory = _dir; // пишемо у тимчасову папку, а не у справжні логи
        }

        public void Dispose()
        {
            AppLogger.LogDirectory = _oldDir;
            try { Directory.Delete(_dir, true); } catch { }
        }

        [Fact]
        public void Info_CreatesFileWithLevelAndMessage()
        {
            AppLogger.Info("Застосунок запущено");

            var text = File.ReadAllText(AppLogger.CurrentLogFile);
            Assert.Contains("[INFO ]", text);
            Assert.Contains("Застосунок запущено", text);
        }

        [Fact]
        public void Error_WritesExceptionTypeAndMessage()
        {
            AppLogger.Error("Не вдалося зберегти настрій", new InvalidOperationException("тестова помилка"));

            var text = File.ReadAllText(AppLogger.CurrentLogFile);
            Assert.Contains("[ERROR]", text);
            Assert.Contains("InvalidOperationException", text);
            Assert.Contains("тестова помилка", text);
        }

        [Fact]
        public void Logging_AppendsLines_DoesNotOverwrite()
        {
            AppLogger.Info("перший");
            AppLogger.Warn("другий");

            var lines = File.ReadAllLines(AppLogger.CurrentLogFile);
            Assert.Equal(2, lines.Length);
        }

        [Fact]
        public void Logging_InvalidDirectory_DoesNotThrow()
        {
            AppLogger.LogDirectory = "Z:\\\\no\\\\such<>drive";

            var ex = Record.Exception(() => AppLogger.Error("збій", new Exception("x")));

            Assert.Null(ex); // збій логування не ламає застосунок
        }
    }
}
