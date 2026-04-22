using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using EmployeeManager.Models;

namespace EmployeeManager.Services
{
    public class EmployeeFileService
    {
        public ObservableCollection<Employee> Load(string path)
        {
            if (!File.Exists(path))
                return new ObservableCollection<Employee>();

            var json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<ObservableCollection<Employee>>(json)
                   ?? new ObservableCollection<Employee>();
        }

        public void Save(string path, ObservableCollection<Employee> employees)
        {
            var json = JsonSerializer.Serialize(
                employees,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(path, json);
        }
    }
}