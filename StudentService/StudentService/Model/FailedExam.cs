using StudentService.Serialization;
using System;

namespace StudentService.Model
{
    public class FailedExam : ISerializable
    {
        public int Id { get; set; }
        public Student Student { get; set; } = new Student();
        public Subject Subject { get; set; } = new Subject();

        public FailedExam() { }

        public FailedExam(Student student, Subject subject)
        {
            Student = student;
            Subject = subject;
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 3)
                throw new ArgumentException("Invalid CSV for FailedExam");

            Id = int.Parse(values[0]);
            Student = new Student { Id = int.Parse(values[1]) };
            Subject = new Subject { Id = int.Parse(values[2]) };
        }

        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                Student?.Id.ToString() ?? "",
                Subject?.Id.ToString() ?? "",
            };
        }
    }
}
