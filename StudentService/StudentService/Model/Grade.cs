using StudentService.Serialization;
using System;

namespace StudentService.Model
{
    public class Grade : ISerializable
    {
        public int Id { get; set; }

        public Student Student { get; set; } = null!;
        public Subject Subject { get; set; } = null!;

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

        public string[] ToCSV() =>
            new[]
            {
                Student.Id.ToString(),
                Subject.Id.ToString(),
                ValueOfGrade.ToString(),
                ExamDate.ToString("d.M.yyyy.")
            };

        public void FromCSV(string[] values)
        {
            ValueOfGrade = int.Parse(values[2]);
            ExamDate = ParseDate(values[3]);
        }

        private static DateOnly ParseDate(string s)
        {
            var parts = s.Trim('.').Split('.', StringSplitOptions.RemoveEmptyEntries);
            int d = int.Parse(parts[0]);
            int m = int.Parse(parts[1]);
            int y = int.Parse(parts[2]);
            return new DateOnly(y, m, d);
        }
    }
}
