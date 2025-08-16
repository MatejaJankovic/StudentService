using StudentService.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace StudentService.GUI.DTO
{
    public class DepartmentDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _departmentID = string.Empty;
        public string DepartmentID
        {
            get => _departmentID;
            set { if (value != _departmentID) { _departmentID = value; OnPropertyChanged(nameof(DepartmentID)); } }
        }

        private string _departmentName = string.Empty;
        public string DepartmentName
        {
            get => _departmentName;
            set { if (value != _departmentName) { _departmentName = value; OnPropertyChanged(nameof(DepartmentName)); } }
        }

        public Professor? DepartmentBoss { get; set; }
        public ObservableCollection<Professor> Professors { get; set; } = new();

        public DepartmentDTO() { }

        public DepartmentDTO(Department d)
        {
            Id = d.Id;
            DepartmentID = d.DepartmentID;         
            DepartmentName = d.DepartmentName;     
            DepartmentBoss = d.DepartmentBoss;
            if (d.professors != null)
                Professors = new ObservableCollection<Professor>(d.professors);
        }

        public Department ToDepartment()
        {
            var dep = new Department(DepartmentID, DepartmentName)
            {
                Id = Id,
                DepartmentBoss = DepartmentBoss
            };
            if (Professors != null)
                dep.professors = new System.Collections.Generic.List<Professor>(Professors);
            return dep;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
