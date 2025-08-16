using System;
using System.ComponentModel;
using System.Globalization;
using StudentService.Model;

namespace StudentService.GUI.DTO
{
    public class GradeDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }

        private int valueOfGrade;
        public int ValueOfGrade
        {
            get => valueOfGrade;
            set { if (value != valueOfGrade) { valueOfGrade = value; OnPropertyChanged(nameof(ValueOfGrade)); } }
        }

        private string examDate = string.Empty;
        public string ExamDate
        {
            get => examDate;
            set { if (value != examDate) { examDate = value; OnPropertyChanged(nameof(ExamDate)); } }
        }

        public GradeDTO() { }

        public GradeDTO(Grade g)
        {
            Id = g.Id;
            StudentId = g.Student?.Id ?? 0;
            SubjectId = g.Subject?.Id ?? 0;
            ValueOfGrade = g.ValueOfGrade;
            ExamDate = g.ExamDate.ToString("d.M.yyyy.", CultureInfo.InvariantCulture);
        }

        public Grade ToModel(Student student, Subject subject)
        {
            var date = DateOnly.ParseExact(ExamDate, "d.M.yyyy.", CultureInfo.InvariantCulture);
            return new Grade(student, subject, ValueOfGrade, date) { Id = Id };
        }

        #region Validation
        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(ValueOfGrade) && (ValueOfGrade < 6 || ValueOfGrade > 10))
                    return "Grade must be between 6 and 10.";
                if (columnName == nameof(ExamDate) &&
                    !DateOnly.TryParseExact(ExamDate, "d.M.yyyy.", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                    return "Date must be in format d.M.yyyy.";
                return string.Empty;
            }
        }
        #endregion

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
