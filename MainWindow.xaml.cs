using System.Windows;
using System.Windows.Input;

namespace EmployeeManager
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Получаем DataContext и вызываем команду редактирования
            var viewModel = DataContext as ViewModels.MainViewModel;
            if (viewModel != null && viewModel.EditCommand.CanExecute(null))
            {
                viewModel.EditCommand.Execute(null);
            }
        }
    }
}