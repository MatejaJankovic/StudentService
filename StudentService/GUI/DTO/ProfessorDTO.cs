using StudentService.Model;
using System;
using System.ComponentModel;
using System.Globalization;

namespace StudentService.GUI.DTO
{
    public class ProfessorDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string _name = string.Empty;
        public string Name { get => _name; set { if (value != _name) { _name = value; OnPropertyChanged(nameof(Name)); } } }

        private string _surname = string.Empty;
        public string Surname { get => _surname; set { if (value != _surname) { _surname = value; OnPropertyChanged(nameof(Surname)); } } }

        private string _dob = string.Empty;
        public string DateOfBirth { get => _dob; set { if (value != _dob) { _dob = value; OnPropertyChanged(nameof(DateOfBirth)); } } }

        public Address Address { get; set; } = new Address();

        private string _phone = string.Empty;
        public string PhoneNumber { get => _phone; set { if (value != _phone) { _phone = value; OnPropertyChanged(nameof(PhoneNumber)); } } }

        private string _email = string.Empty;
        public string Email { get => _email; set { if (value != _email) { _email = value; OnPropertyChanged(nameof(Email)); } } }

        private string _ssn = string.Empty;
        public string SocSecNum { get => _ssn; set { if (value != _ssn) { _ssn = value; OnPropertyChanged(nameof(SocSecNum)); } } }

        private string _title = string.Empty;
        public string Title { get => _title; set { if (value != _title) { _title = value; OnPropertyChanged(nameof(Title)); } } }

        private int _years;
        public int YearsOfService { get => _years; set { if (value != _years) { _years = value; OnPropertyChanged(nameof(YearsOfService)); } } }

        public Department? Department { get; set; }

        public ProfessorDTO() { }

        public ProfessorDTO(Professor p)
        {
            Id = p.Id;
            Name = p.Name;
            Surname = p.Surname;
            DateOfBirth = p.DateOfBirth.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            Address = p.Address;
            PhoneNumber = p.PhoneNumber;
            Email = p.Email;
            SocSecNum = p.SocSecNum;
            Title = p.Title;                 
            YearsOfService = p.YearsOfService;
            Department = p.Department;
        }

        public Professor ToProfessor()
        {
            var dob = DateOnly.ParseExact(DateOfBirth, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var prof = new Professor(Surname, Name, dob, Address, PhoneNumber, Email, SocSecNum, Title, YearsOfService)
            {
                Id = Id,
                Department = Department
            };
            return prof;
        }

        #region Validation
        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(Name) && string.IsNullOrWhiteSpace(Name)) return "Name is required.";
                if (columnName == nameof(Surname) && string.IsNullOrWhiteSpace(Surname)) return "Surname is required.";
                if (columnName == nameof(DateOfBirth) && !DateOnly.TryParseExact(DateOfBirth, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    return "Use format yyyy-MM-dd.";
                if (columnName == nameof(Email) && (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))) return "Email is invalid.";
                return string.Empty;
            }
        }
        #endregion

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
