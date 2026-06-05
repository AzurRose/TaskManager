using System;
using System.Windows.Input;

namespace TaskManager
{
    /// <summary>
    /// Универсальная реализация ICommand.
    /// Позволяет передавать логику через лямбды, не создавая отдельный класс на каждую кнопку.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter) => _execute(parameter);

        public event EventHandler? CanExecuteChanged;

        /// <summary>
        /// Вызывается вручную, чтобы WPF перепроверил, активна ли кнопка.
        /// </summary>
        public void RaiseCanExecuteChanged()
            => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
