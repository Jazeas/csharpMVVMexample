using System.ComponentModel;

namespace EmployeeManager.Models
{
    public class Employee : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _fullName;
        private string _position;
        private string _department;
        private int _age;

        public int Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }

        public string FullName
        {
            get => _fullName;
            set
            {
                _fullName = value;
                OnPropertyChanged(nameof(FullName));
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                _position = value;
                OnPropertyChanged(nameof(Position));
            }
        }

        public string Department
        {
            get => _department;
            set
            {
                _department = value;
                OnPropertyChanged(nameof(Department));
            }
        }

        // поле для демонстрации числовой валидации
        public int Age
        {
            get => _age;
            set
            {
                _age = value;
                OnPropertyChanged(nameof(Age));
            }
        }

        // ===== VALIDATION =====

        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(FullName):
                        if (string.IsNullOrWhiteSpace(FullName))
                            return "Введите ФИО";
                        break;

                    case nameof(Position):
                        if (string.IsNullOrWhiteSpace(Position))
                            return "Введите должность";
                        break;

                    case nameof(Department):
                        if (string.IsNullOrWhiteSpace(Department))
                            return "Введите отдел";
                        break;

                    case nameof(Age):
                        if (Age <= 0 || Age > 100)
                            return "Возраст должен быть от 1 до 100";
                        break;
                }

                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}