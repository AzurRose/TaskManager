using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TaskManager
{
    /// <summary>
    /// ViewModel главного окна. Содержит всю логику работы со списком задач.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _newTaskTitle = string.Empty;
        private int _nextId = 1;

        // ObservableCollection автоматически уведомляет ListView
        // при добавлении/удалении элементов
        public ObservableCollection<TaskItem> Tasks { get; } = new();

        public string NewTaskTitle
        {
            get => _newTaskTitle;
            set
            {
                _newTaskTitle = value;
                OnPropertyChanged();
                // Перепроверяем, можно ли выполнить команду добавления
                ((RelayCommand)AddTaskCommand).RaiseCanExecuteChanged();
            }
        }

        // ---- Счётчики для информационной панели ----

        public int TotalCount => Tasks.Count;

        public int ActiveCount => Tasks.Count(t => !t.IsCompleted);

        public int CompletedCount => Tasks.Count(t => t.IsCompleted);

        // ---- Команды ----

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        public MainViewModel()
        {
            AddTaskCommand = new RelayCommand(
                execute: _ => AddTask(),
                canExecute: _ => !string.IsNullOrWhiteSpace(NewTaskTitle)
            );

            DeleteTaskCommand = new RelayCommand(
                execute: param =>
                {
                    if (param is TaskItem task)
                        DeleteTask(task);
                }
            );

            // Подписываемся на изменение коллекции, чтобы пересчитывать счётчики
            Tasks.CollectionChanged += OnTasksCollectionChanged;
        }

        private void AddTask()
        {
            var task = new TaskItem
            {
                Id = _nextId++,
                Title = NewTaskTitle.Trim()
            };

            // Подписываемся на изменение IsCompleted конкретной задачи
            task.PropertyChanged += OnTaskPropertyChanged;

            Tasks.Add(task);
            NewTaskTitle = string.Empty;
            RefreshCounts();
        }

        private void DeleteTask(TaskItem task)
        {
            task.PropertyChanged -= OnTaskPropertyChanged;
            Tasks.Remove(task);
            RefreshCounts();
        }

        private void OnTasksCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
            => RefreshCounts();

        private void OnTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Когда пользователь ставит/снимает галочку — обновляем счётчики
            if (e.PropertyName == nameof(TaskItem.IsCompleted))
                RefreshCounts();
        }

        private void RefreshCounts()
        {
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(ActiveCount));
            OnPropertyChanged(nameof(CompletedCount));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
