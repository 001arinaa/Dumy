using System;
using System.Windows;
using System.Windows.Threading;
using DumyWPF.Data;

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

            try
            {
                // Створює dumy.db з 18 практиками та таблицю звичок (якщо її ще немає)
                DatabaseInitializer.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося ініціалізувати базу даних:\n" + ex.Message,
                    "Dumy", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            base.OnStartup(e);
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                "Сталася непередбачена помилка в інтерфейсі:\n" + e.Exception.Message,
                "Dumy",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            e.Handled = true;
        }
    }
}