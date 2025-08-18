using StudentService.Serialization;
using System;
using System.Globalization;

namespace StudentService.Model
{
    public class Grade : ISerializable
    {
        public int Id { get; set; }

        public Student? Student { get; set; }
        public Subject? Subject { get; set; }

        public int ValueOfGrade { get; set; }
        public DateOnly ExamDate { get; set; }

        public Grade() { }

        public Grade(Student student, Subject subject, int valueOfGrade, DateOnly examDate)
        {
            Student = student;
            Subject = subject;
            ValueOfGrade = valueOfGrade;
            ExamDate = examDate;
        }


        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                Student?.Id.ToString() ?? "",
                Subject?.Id.ToString() ?? "",
                ValueOfGrade.ToString(),
                ExamDate.ToString("d.M.yyyy.", CultureInfo.InvariantCulture)
            };
        }

        public void FromCSV(string[] v)
        {
            if (v is null || v.Length < 4) throw new ArgumentException("Invalid Grade CSV row.");

            int offset = 0;
            if (v.Length == 5)
            {
                Id = int.Parse(v[0], CultureInfo.InvariantCulture);
                offset = 1;
            }
            else
            {
                Id = 0; 
            }

            int studentId = int.Parse(v[offset + 0], CultureInfo.InvariantCulture);
            int subjectId = int.Parse(v[offset + 1], CultureInfo.InvariantCulture);

            Student = new Student { Id = studentId };
            Subject = new Subject { Id = subjectId };

            ValueOfGrade = int.Parse(v[offset + 2], CultureInfo.InvariantCulture);
            ExamDate = ParseDate(v[offset + 3]);
        }

        private static DateOnly ParseDate(string s)
        {
            s = (s ?? "").Trim();

            if (DateOnly.TryParseExact(s, "d.M.yyyy.", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ||
                DateOnly.TryParseExact(s, "dd.MM.yyyy.", CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ||
                DateOnly.TryParseExact(s, "d.M.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ||
                DateOnly.TryParseExact(s, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ||
                DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            {
                return d;
            }

            var parts = s.Trim('.').Split('.', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3 &&
                int.TryParse(parts[0], out int day) &&
                int.TryParse(parts[1], out int month) &&
                int.TryParse(parts[2], out int year))
            {
                return new DateOnly(year, month, day);
            }

            return DateOnly.FromDateTime(DateTime.Today);
        }
    }
}
