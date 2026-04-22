using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using EmployeeManager.Commands;
using EmployeeManager.Models;
using EmployeeManager.Services;

namespace EmployeeManager.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly EmployeeFileService _fileService;
        private const string FilePath = "employees.json";

        public ObservableCollection<Employee> Employees { get; set; }

        public ICollectionView EmployeesView { get; set; }

        private Employee _selectedEmployee;
        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged(nameof(SelectedEmployee));
            }
        }

        // ===== ПОИСК =====
        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                FilterEmployees();
            }
        }

        // ===== COMMANDS =====
        public ICommand AddCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }

        public MainViewModel()
        {
            _fileService = new EmployeeFileService();

            AddCommand = new RelayCommand(_ => AddEmployee());
            EditCommand = new RelayCommand(_ => EditEmployee(), _ => SelectedEmployee != null);
            DeleteCommand = new RelayCommand(_ => DeleteEmployee(), _ => SelectedEmployee != null);
            LoadCommand = new RelayCommand(_ => Load());
            SaveCommand = new RelayCommand(_ => Save());

            Load();
        }

        // ===== ЗАГРУЗКА =====
        private void Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    Employees = _fileService.Load(FilePath);
                }
                else
                {
                    // ТЕСТОВЫЕ СОТРУДНИКИ
                    Employees = new ObservableCollection<Employee>
                    {
                        new Employee{Id=1, FullName="Иванов Иван Иванович", Age=30, Position="Разработчик", Department="IT"},
                        new Employee{Id=2, FullName="Петрова Анна Сергеевна", Age=27, Position="Дизайнер", Department="UX"},
                        new Employee{Id=3, FullName="Сидоров Петр Алексеевич", Age=35, Position="Менеджер", Department="Продажи"},
                        new Employee{Id=4, FullName="Козлова Елена Дмитриевна", Age=29, Position="Тестировщик", Department="QA"},
                        new Employee{Id=5, FullName="Смирнов Алексей Владимирович", Age=41, Position="Аналитик", Department="Аналитика"}
                    };
                }

                EmployeesView = CollectionViewSource.GetDefaultView(Employees);
                OnPropertyChanged(nameof(EmployeesView));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        // ===== СОХРАНЕНИЕ =====
        private void Save()
        {
            try
            {
                _fileService.Save(FilePath, Employees);
                MessageBox.Show("Данные сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        // ===== ФИЛЬТР =====
        private void FilterEmployees()
        {
            if (EmployeesView == null) return;

            EmployeesView.Filter = obj =>
            {
                if (obj is not Employee emp)
                    return false;

                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;

                return emp.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                    || emp.Position.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                    || emp.Department.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
            };
        }

        private void AddEmployee()
        {
            var emp = new Employee
            {
                Id = Employees.Count + 1,
                Age = 25
            };

            OpenDetail(emp, true);
        }

        private void EditEmployee()
        {
            OpenDetail(SelectedEmployee, false);
        }

        private void OpenDetail(Employee employee, bool isNew)
        {
            var vm = new DetailViewModel(employee);

            var window = new Views.DetailWindow
            {
                DataContext = vm,
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true && isNew)
                Employees.Add(vm.CurrentEmployee);
        }

        private void DeleteEmployee()
        {
            if (SelectedEmployee == null) return;

            if (MessageBox.Show("Удалить сотрудника?",
                "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Employees.Remove(SelectedEmployee);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}