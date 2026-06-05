using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace TaskManager
{
    /// <summary>
    /// Модель одной задачи. Реализует INotifyPropertyChanged,
    /// чтобы UI автоматически обновлялся при изменении свойств.
    /// </summary>
    public class TaskItem : INotifyPropertyChanged
    {
        private bool _isCompleted;
        private string _title = string.Empty;

        public int Id { get; set; }

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                _isCompleted = value;
                OnPropertyChanged();
                // При изменении IsCompleted уведомляем UI,
                // что связанное свойство TextDecoration тоже изменилось
                OnPropertyChanged(nameof(TextDecoration));
            }
        }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Возвращает зачёркивание для выполненных задач,
        /// или None для активных — биндится прямо в XAML.
        /// </summary>
        public TextDecorationCollection? TextDecoration =>
            IsCompleted ? TextDecorations.Strikethrough : null;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
