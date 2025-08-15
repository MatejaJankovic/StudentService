using StudentService.Serialization;
using System;
using System.Globalization;

namespace StudentService.Model
{
    public class Grade : ISerializable
    {
        public int Id { get; set; }
        public Student Student { get; set; }
        public Subject Subject { get; set; }
        public int ValueOfGrade { get; set; }   
        public DateOnly? ExamDate { get; set; } 

        public Grade() { }

        public Grade(Student student, Subject subject)
        {
            Student = student;
            Subject = subject;
        }

        public Grade(Student student, Subject subject, int valueOfGrade, DateOnly? examDate)
            : this(student, subject)
        {
            ValueOfGrade = valueOfGrade;
            ExamDate = examDate;
        }

        public string[] ToCSV()
        {
            var dateStr = ExamDate.HasValue
                ? ExamDate.Value.ToString("d.M.yyyy.", CultureInfo.InvariantCulture)
                : "";

            return new[]
            {
                Id.ToString(CultureInfo.InvariantCulture),
                Student?.Id.ToString(CultureInfo.InvariantCulture) ?? "0",
                Subject?.Id.ToString(CultureInfo.InvariantCulture) ?? "0",
                ValueOfGrade.ToString(CultureInfo.InvariantCulture),
                dateStr
            };
        }

        public void FromCSV(string[] values)
        {
            int i = 0;
            if (values.Length == 5)
            {
                Id = int.Parse(values[i++], CultureInfo.InvariantCulture);
            }
            else
            {
                Id = 0;
            }

            int sid = int.Parse(values[i++], CultureInfo.InvariantCulture);
            int pid = int.Parse(values[i++], CultureInfo.InvariantCulture);
            Student = new Student { Id = sid };
            Subject = new Subject { Id = pid };

            ValueOfGrade = int.Parse(values[i++], CultureInfo.InvariantCulture);

            var dateTxt = (values.Length > i ? values[i] : "")?.Trim();
            if (!string.IsNullOrWhiteSpace(dateTxt))
            {
                var fmts = new[] { "d.M.yyyy.", "dd.MM.yyyy.", "d.M.yyyy", "dd.MM.yyyy" };
                if (DateTime.TryParseExact(dateTxt, fmts, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                {
                    ExamDate = DateOnly.FromDateTime(dt);
                }
                else if (DateTime.TryParse(dateTxt, new CultureInfo("sr-RS"), DateTimeStyles.None, out var dt2))
                {
                    ExamDate = DateOnly.FromDateTime(dt2);
                }
                else
                {
                    ExamDate = null;
                }
            }
            else
            {
                ExamDate = null;
            }
        }
    }
}
