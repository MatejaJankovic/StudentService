using StudentService.Serialization;

namespace StudentService.Model
{
    public class Grade : ISerializable
    {
        public int Id { get; set; }
        public Student Student { get; set; } = new();
        public Subject Subject { get; set; } = new();
        public int ValueOfGrade { get; set; }
        public DateOnly? ExamDate { get; set; }

        public Grade() { }
        public Grade(Student student, Subject subject)
        { Student = student; Subject = subject; ValueOfGrade = 0; ExamDate = null; }

        public void FromCSV(string[] v)
        {
            Id = int.Parse(v[0]);
            Student = new Student { Id = int.Parse(v[1]) };
            Subject = new Subject { Id = int.Parse(v[2]) };
            ValueOfGrade = int.Parse(v[3]);

            if (DateOnly.TryParse(v[4], out var d)) ExamDate = d;
            else if (DateOnly.TryParseExact(v[4], "dd.MM.yyyy.", null, System.Globalization.DateTimeStyles.None, out var d1)) ExamDate = d1;
            else if (DateOnly.TryParseExact(v[4], "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var d2)) ExamDate = d2;
            else ExamDate = null;
        }

        public string[] ToCSV() => new[]
        {
            Id.ToString(),
            Student.Id.ToString(),
            Subject.Id.ToString(),
            ValueOfGrade.ToString(),
            (ExamDate?.ToString("dd.MM.yyyy.") ?? "")
        };
    }
}
