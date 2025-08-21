using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using StudentService.Model;

namespace GUI.DTO
{
    public class StudentDTO : IDataErrorInfo, INotifyPropertyChanged
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNum { get; set; } = string.Empty;

        public string DateOfBirth { get; set; } =
            DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        public string Indeks { get; set; } = string.Empty;

        private int _currentYearBinding;
        public int CurrentYearBinding
        {
            get => _currentYearBinding;
            set { if (_currentYearBinding != value) { _currentYearBinding = value; OnPropertyChanged(nameof(CurrentYearBinding)); } }
        }

        public int StatusBinding { get; set; }

        public AddressDTO Address { get; set; } = new AddressDTO();

        public ObservableCollection<Grade> PassedExams { get; set; } = new();
        public ObservableCollection<FailedExam> FailedExams { get; set; } = new();

        public StudentDTO() { }

        public StudentDTO(Student s)
        {
            if (s == null) return;

            Id = s.Id;
            Name = s.Name ?? string.Empty;
            Surname = s.Surname ?? string.Empty;
            Email = s.Email ?? string.Empty;
            PhoneNum = s.PhoneNumber ?? string.Empty;
            DateOfBirth = s.BDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            Indeks = s.Index?.ToString() ?? string.Empty;
            CurrentYearBinding = Math.Max(0, s.CurrentYear - 1);
            StatusBinding = s.Status == StatusFinance.BUDGET ? 0 : 1;
            Address = new AddressDTO(s.Address ?? new Address());

            var pe = (IEnumerable<Grade>?)s.PassedExams ?? Enumerable.Empty<Grade>();
            PassedExams = new ObservableCollection<Grade>(pe);

            var fe = (IEnumerable<FailedExam>?)s.FailedExams ?? Enumerable.Empty<FailedExam>();
            FailedExams = new ObservableCollection<FailedExam>(fe);
        }

        public Student ToStudent()
        {
            var idx = StudentService.Model.Index.Parse(Indeks);
            var dob = DateOnly.ParseExact(DateOfBirth, "yyyy-MM-dd", CultureInfo.InvariantCulture);

            return new Student(
                Surname,
                Name,
                dob,
                Address.ToAddress(),
                PhoneNum,
                Email,
                idx,
                CurrentYearBinding + 1,
                StatusBinding == 0 ? StatusFinance.BUDGET : StatusFinance.SELF_FINANCING)
            {
                Id = this.Id,
                PassedExams = new ObservableCollection<Grade>(
                    (IEnumerable<Grade>?)this.PassedExams ?? Enumerable.Empty<Grade>()),
                FailedExams = new List<FailedExam>(
                    (IEnumerable<FailedExam>?)this.FailedExams ?? Enumerable.Empty<FailedExam>())
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private static readonly Regex _nameRegex = new(@"^\p{Lu}\p{Ll}{2,}$");
        private static readonly Regex _mailRegex = new(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        private static readonly Regex _indexRegex = new(@"^[A-Za-z]{1,3}[-/]\d{1,3}[-/]\d{4}$");

        public string Error => string.Empty;

        public string this[string columnName] =>
            columnName switch
            {
                nameof(Name) => string.IsNullOrWhiteSpace(Name) || !_nameRegex.IsMatch(Name)
                    ? "Name must start with uppercase and have at least 3 letters."
                    : string.Empty,
                nameof(Surname) => string.IsNullOrWhiteSpace(Surname) || !_nameRegex.IsMatch(Surname)
                    ? "Surname must start with uppercase and have at least 3 letters."
                    : string.Empty,
                nameof(Email) => string.IsNullOrWhiteSpace(Email) || !_mailRegex.IsMatch(Email)
                    ? "Invalid e-mail format."
                    : string.Empty,
                nameof(PhoneNum) => string.IsNullOrWhiteSpace(PhoneNum)
                    ? "Phone is required."
                    : string.Empty,
                nameof(DateOfBirth) => DateOnly.TryParseExact(DateOfBirth, "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
                    ? string.Empty
                    : "Use format yyyy-MM-dd.",
                nameof(Indeks) => string.IsNullOrWhiteSpace(Indeks) || !_indexRegex.IsMatch(Indeks)
                    ? "Index format: RA-123/2021 or RA/123/2021"
                    : string.Empty,
                _ => string.Empty
            };

        public string IsValid =>
            new[] { nameof(Name), nameof(Surname), nameof(Email), nameof(PhoneNum), nameof(DateOfBirth), nameof(Indeks) }
                .Select(p => this[p])
                .FirstOrDefault(e => !string.IsNullOrEmpty(e)) ?? string.Empty;
    }
}
