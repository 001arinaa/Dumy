using System;
using System.Windows;
using System.Windows.Threading;
using DumyWPF.Data;
using DumyWPF.Services;

namespace DumyWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            AppLogger.Info("Застосунок запущено");

            try
            {
                // Створює dumy.db з 18 практиками та таблицю звичок (якщо її ще немає)
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                AppLogger.Error("Не вдалося ініціалізувати базу даних", ex);
                MessageBox.Show("Не вдалося ініціалізувати базу даних:\n" + ex.Message,
                    "Dumy", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            AppLogger.Info("Застосунок закрито");
            base.OnExit(e);
        }

        private static void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            AppLogger.Error("Критичний необроблений виняток", e.ExceptionObject as Exception);
        }

        private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            AppLogger.Error("Необроблений виняток у фоновому завданні", e.Exception);
            e.SetObserved();
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            AppLogger.Error("Необроблений виняток в інтерфейсі", e.Exception);
            MessageBox.Show(
                "Сталася непередбачена помилка в інтерфейсі:\n" + e.Exception.Message,
                "Dumy",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
         

            e.Handled = true;
        }
    }
}