using System;
using System.ComponentModel; // Not strictly needed for this file, but good practice for INotifyPropertyChanged context
using System.Runtime.CompilerServices;
using System.Windows.Input; // Crucial for ICommand and CommandManager

namespace EmployeeManagementSystem.Utilities
{
    /// <summary>
    /// Универсальная реализация ICommand, позволяющая делегировать логику выполнения и проверки возможности выполнения.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute; // Делегат для метода выполнения команды
        private readonly Predicate<object> _canExecute; // Делегат для метода проверки возможности выполнения команды

        /// <summary>
        /// Событие, которое возникает при изменении условий, влияющих на возможность выполнения команды.
        /// </summary>
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; } // Подписываемся на стандартное событие WPF для переоценки команд
            remove { CommandManager.RequerySuggested -= value; } // Отписываемся от события
        }

        /// <summary>
        /// Инициализирует новый экземпляр класса RelayCommand.
        /// </summary>
        /// <param name="execute">Метод для выполнения команды.</param>
        /// <param name="canExecute">Метод для проверки возможности выполнения команды. Может быть null, если команда всегда доступна.</param>
        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute)); // Проверяем, что метод выполнения не null
            _canExecute = canExecute;
        }

        /// <summary>
        /// Определяет, может ли команда выполняться в текущем состоянии.
        /// </summary>
        /// <param name="parameter">Параметр, используемый командой. Может быть null.</param>
        /// <returns>True, если команда может быть выполнена; в противном случае false.</returns>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter); // Если canExecute не задан, команда всегда доступна
        }

        /// <summary>
        /// Выполняет логику команды.
        /// </summary>
        /// <param name="parameter">Параметр, используемый командой. Может быть null.</param>
        public void Execute(object parameter)
        {
            _execute(parameter); // Вызываем метод выполнения команды
        }

        /// <summary>
        /// Метод, который может быть вызван для принудительной переоценки состояния CanExecute.
        /// Использует CommandManager.InvalidateRequerySuggested() для уведомления WPF.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
