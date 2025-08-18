using System;
using StudentService.Serialization;

namespace StudentService.Model
{
    public class FailedExam : ISerializable
    {
        public int Id { get; set; }

        public Student Student { get; set; } = new();
        public Subject Subject { get; set; } = new();

        public FailedExam() { }

        public FailedExam(Student student, Subject subject)
        {
            Student = student;
            Subject = subject;
        }

        public void FromCSV(string[] v)
        {
            if (v == null) throw new ArgumentNullException(nameof(v));

            if (v.Length == 2)
            {
                Id = 0;
                Student = new Student { Id = int.Parse(v[0]) };
                Subject = new Subject { Id = int.Parse(v[1]) };
            }
            else if (v.Length >= 3)
            {
                Id = int.Parse(v[0]);
                Student = new Student { Id = int.Parse(v[1]) };
                Subject = new Subject { Id = int.Parse(v[2]) };
            }
            else
            {
                throw new FormatException($"FailedExam: očekivane 2 ili 3 kolone, dobijeno {v.Length}.");
            }
        }

        public string[] ToCSV() =>
            new[] { Id.ToString(), Student.Id.ToString(), Subject.Id.ToString() };
    }
}
