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
            Id = int.Parse(v[0]);
            Student = new Student { Id = int.Parse(v[1]) };
            Subject = new Subject { Id = int.Parse(v[2]) };
        }

        public string[] ToCSV() =>
            new[] { Id.ToString(), Student.Id.ToString(), Subject.Id.ToString() };
    }
}
