using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using EmployeeManager.Commands;
using EmployeeManager.Models;

namespace EmployeeManager.ViewModels
{
    public class DetailViewModel : INotifyPropertyChanged
    {
        private readonly Employee _originalEmployee;

        public Employee CurrentEmployee { get; set; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public DetailViewModel(Employee employee)
        {
            _originalEmployee = employee;

            CurrentEmployee = new Employee
            {
                Id = employee.Id,
                FullName = employee.FullName,
                Position = employee.Position,
                Department = employee.Department,
                Age = employee.Age
            };

            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => Cancel());
        }

        private void Save()
        {
            if (!IsValid())
                return;

            _originalEmployee.FullName = CurrentEmployee.FullName;
            _originalEmployee.Position = CurrentEmployee.Position;
            _originalEmployee.Department = CurrentEmployee.Department;
            _originalEmployee.Age = CurrentEmployee.Age;

            Close(true);
        }

        private bool IsValid()
        {
            var props = typeof(Employee).GetProperties();

            foreach (var prop in props)
            {
                var error = CurrentEmployee[prop.Name];
                if (error != null)
                {
                    MessageBox.Show(error);
                    return false;
                }
            }

            return true;
        }

        private void Cancel() => Close(false);

        private void Close(bool result)
        {
            var window = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive);

            if (window != null)
            {
                window.DialogResult = result;
                window.Close();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}