using System.ComponentModel;
using StudentService.Model;

namespace StudentService.GUI.DTO
{
    public class SubjectDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _code = string.Empty;
        public string Code
        {
            get => _code;
            set { if (value != _code) { _code = value; OnPropertyChanged(nameof(Code)); } }
        }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set { if (value != _name) { _name = value; OnPropertyChanged(nameof(Name)); } }
        }

        private string _semester = string.Empty; 
        public string Semester
        {
            get => _semester;
            set { if (value != _semester) { _semester = value; OnPropertyChanged(nameof(Semester)); } }
        }

        private int _yearOfStudy; 
        public int YearOfStudy
        {
            get => _yearOfStudy;
            set { if (value != _yearOfStudy) { _yearOfStudy = value; OnPropertyChanged(nameof(YearOfStudy)); } }
        }

        private int _espb;
        public int Espb
        {
            get => _espb;
            set { if (value != _espb) { _espb = value; OnPropertyChanged(nameof(Espb)); } }
        }

        public Professor? Professor { get; set; }

        public SubjectDTO() { }

        public SubjectDTO(Subject s)
        {
            Id = s.Id;
            Code = s.id;
            Name = s.Name;
            Semester = s.Semester;
            YearOfStudy = s.YearOfStudy;
            Espb = s.Espb;
            Professor = s.Professor;
        }

        public Subject ToSubject()
        {
            var subject = new Subject(Code, Name, Espb, Professor, Semester, YearOfStudy)
            {
                Id = this.Id 
            };
            return subject;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
