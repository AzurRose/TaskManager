using System.Windows;
using System.Windows.Input;

namespace TaskManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Добавление задачи по нажатию Enter в текстовом поле
        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                // Берём ViewModel из DataContext и вызываем команду
                if (DataContext is MainViewModel vm &&
                    vm.AddTaskCommand.CanExecute(null))
                {
                    vm.AddTaskCommand.Execute(null);
                }
            }
        }
    }
}
