using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using DumyWPF.Services;

namespace DumyWPF.ViewModels
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>Виконує синхронну дію й показує зрозуміле повідомлення замість падіння застосунку.</summary>
        protected static void RunSafe(Action action)
        {
            ArgumentNullException.ThrowIfNull(action);

            try
            {
                action();
            }
            catch (Exception ex)
            {
                AppLogger.Error("Помилка під час виконання дії", ex);
                MessageBox.Show("Сталася помилка:\n" + ex.Message, "Dumy",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>Виконує асинхронну дію й показує зрозуміле повідомлення замість падіння застосунку.</summary>
        protected static async Task RunSafeAsync(Func<Task> action)
        {
            ArgumentNullException.ThrowIfNull(action);

            try
            {
                await action();
            }
            catch (Exception ex)
            {
                AppLogger.Error("Помилка під час виконання дії", ex);
                MessageBox.Show("Сталася помилка:\n" + ex.Message, "Dumy",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}