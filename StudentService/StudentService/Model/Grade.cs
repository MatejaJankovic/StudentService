using StudentService.Serialization;
using System;
using System.Globalization;

namespace StudentService.Model
{
    public class Grade : ISerializable
    {
        public int Id { get; set; }
        public Student Student { get; set; } = new Student();  
        public Subject Subject { get; set; } = new Subject();  
        public int ValueOfGrade { get; set; }
        public DateOnly? ExamDate { get; set; }

        private static readonly string[] DateFormats = { "dd.MM.yyyy.", "d.M.yyyy.", "yyyy-MM-dd" };

        public Grade() { }

        public Grade(Student student, Subject subject)
        {
            Student = student;
            Subject = subject;
            ValueOfGrade = 0;
            ExamDate = null;
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 5)
                throw new ArgumentException("Invalid CSV for Grade");

            Id = int.Parse(values[0]);
            Student = new Student { Id = int.Parse(values[1]) };
            Subject = new Subject { Id = int.Parse(values[2]) };
            ValueOfGrade = int.Parse(values[3]);

            var rawDate = (values[4] ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(rawDate))
            {
                ExamDate = null;
            }
            else
            {
                if (DateOnly.TryParseExact(rawDate, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                    ExamDate = date;
                else
                    throw new FormatException($"Unsupported date format: '{rawDate}'");
            }
        }

        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                Student?.Id.ToString() ?? "",
                Subject?.Id.ToString() ?? "",
                ValueOfGrade.ToString(CultureInfo.InvariantCulture),
                ExamDate.HasValue ? ExamDate.Value.ToString("dd.MM.yyyy.", CultureInfo.InvariantCulture) : ""
            };
        }
    }
}
