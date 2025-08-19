using StudentService.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using IndexModel = StudentService.Model.Index;

namespace StudentService.GUI.DTO
{
    public class StudentDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string _indeks = string.Empty;
        public string Indeks { get => _indeks; set { if (value != _indeks) { _indeks = value; OnPropertyChanged(nameof(Indeks)); } } }

        private string _name = string.Empty;
        public string Name { get => _name; set { if (value != _name) { _name = value; OnPropertyChanged(nameof(Name)); } } }

        private string _birhtDate = string.Empty; 
        public string DateOfBirth { get => _birhtDate; set { if (value != _birhtDate) { _birhtDate = value; OnPropertyChanged(nameof(DateOfBirth)); } } }

        private string _surname = string.Empty;
        public string Surname { get => _surname; set { if (value != _surname) { _surname = value; OnPropertyChanged(nameof(Surname)); } } }

        private int _currentYear = 0;
        public int CurrentYear { get => _currentYear; set { if (value != _currentYear) { _currentYear = value; OnPropertyChanged(nameof(CurrentYear)); } } }

        private string _phone = string.Empty;
        public string PhoneNum { get => _phone; set { if (value != _phone) { _phone = value; OnPropertyChanged(nameof(PhoneNum)); } } }

        private string _email = string.Empty;
        public string Email { get => _email; set { if (value != _email) { _email = value; OnPropertyChanged(nameof(Email)); } } }

        private StatusFinance _status = StatusFinance.BUDGET;
        public int StatusBinding
        {
            get => _status == StatusFinance.BUDGET ? 0 : 1;
            set
            {
                var newStatus = value == 0 ? StatusFinance.BUDGET : StatusFinance.SELF_FINANCING;
                if (_status != newStatus) { _status = newStatus; OnPropertyChanged(nameof(StatusBinding)); }
            }
        }

        public ObservableCollection<Grade> PassedExams { get; set; } = new();
        public ObservableCollection<FailedExam> FailedExams { get; set; } = new();

        public Address address { get; set; } = new Address();

        public StudentDTO() { }

        public StudentDTO(Student student)
        {
            Id = student.Id;
            Name = student.Name;
            Surname = student.Surname;
            address = student.Address;
            PhoneNum = student.PhoneNumber;
            Email = student.Email;

            Indeks = student.Index.ToString();
            CurrentYear = (student.CurrentYear <= 0 ? 0 : student.CurrentYear - 1);
            _status = student.Status;

            PassedExams = student.PassedExams != null
                ? new ObservableCollection<Grade>(student.PassedExams)
                : new ObservableCollection<Grade>();

            FailedExams = student.FailedExams != null
                ? new ObservableCollection<FailedExam>(student.FailedExams)
                : new ObservableCollection<FailedExam>();

            DateOfBirth = student.BDate.ToString("yyyy-MM-dd");
        }

        public Student ToStudent()
        {
            var index = IndexModel.Parse(Indeks);
            var dateOfBirth = DateOnly.ParseExact(DateOfBirth, "yyyy-MM-dd", CultureInfo.InvariantCulture);

            var s = new Student(
                Surname,
                Name,
                dateOfBirth,
                address,
                PhoneNum,
                Email,
                index,
                CurrentYear + 1,
                _status)
            {
                Id = this.Id
            };

            s.PassedExams = PassedExams != null
                ? new ObservableCollection<Grade>(PassedExams)
                : new ObservableCollection<Grade>();

            s.FailedExams = FailedExams != null
                ? new List<FailedExam>(FailedExams)
                : new List<FailedExam>();

            return s;
        }

        #region Validation
        public string Error => string.Empty;

        private readonly Regex _indeksRegex = new(@"^[A-Za-z]{1,3}[-/]\d{1,3}[-/]\d{4}$");
        private readonly Regex _nameRegex = new(@"^\p{Lu}\p{Ll}{2,}$");
        private readonly Regex _prezimeRegex = new(@"^\p{Lu}\p{Ll}{2,}$");
        private readonly Regex _mailRegex = new(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(Name) && (string.IsNullOrWhiteSpace(Name) || !_nameRegex.IsMatch(Name)))
                    return "Name must start with uppercase and have at least 3 letters.";
                if (columnName == nameof(DateOfBirth) && !DateOnly.TryParseExact(DateOfBirth, "yyyy-MM-dd", CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _))
                    return "Use format yyyy-MM-dd.";
                if (columnName == nameof(Indeks) && (string.IsNullOrWhiteSpace(Indeks) || !_indeksRegex.IsMatch(Indeks)))
                    return "Index format: RA-123-2021 or RA/123/2021.";
                if (columnName == nameof(Surname) && (string.IsNullOrWhiteSpace(Surname) || !_prezimeRegex.IsMatch(Surname)))
                    return "Surname must start with uppercase and have at least 3 letters.";
                if (columnName == nameof(Email) && (string.IsNullOrWhiteSpace(Email) || !_mailRegex.IsMatch(Email)))
                    return "Invalid email.";
                return string.Empty;
            }
        }
        #endregion

        public string IsValid
        {
            get
            {
                foreach (var p in new[] { nameof(Name), nameof(Surname), nameof(Email), nameof(Indeks), nameof(DateOfBirth) })
                {
                    var err = this[p];
                    if (!string.IsNullOrEmpty(err)) return err!;
                }
                return string.Empty;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
