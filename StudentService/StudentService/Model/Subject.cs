using StudentService.Serialization;

namespace StudentService.Model
{
    public class Subject : ISerializable
    {
        public int Id { get; set; }
        public string id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Semester { get; set; } = "";
        public int YearOfStudy { get; set; }
        public Professor? Professor { get; set; }
        public int Espb { get; set; }

        public List<Student> StudentsPassed { get; set; } = new();
        public List<Student> StudentsFailled { get; set; } = new();

        public Subject() { }

        public Subject(int id, string name, string semester, int yearOfStudy, Professor? professor, int points)
        {
            Id = id; Name = name; Semester = semester; YearOfStudy = yearOfStudy; Professor = professor; Espb = points;
        }

        public Subject(string code, string name, int points, Professor? profesor, string semester, int year)
        {
            id = code; Name = name; Espb = points; Professor = profesor; Semester = semester; YearOfStudy = year;
        }

        public string[] ToCSV()
        {
            var professorId = Professor != null ? Professor.Id.ToString() : "";
            return new[]
            {
                Id.ToString(),
                id,
                Name,
                Semester,
                YearOfStudy.ToString(),
                professorId,
                Espb.ToString()
            };
        }

        public void FromCSV(string[] v)
        {
            Id = int.Parse(v[0]);
            id = v[1];
            Name = v[2];
            Semester = v[3];
            YearOfStudy = int.Parse(v[4]);
            Professor = v[5] != "" ? new Professor { Id = int.Parse(v[5]) } : null;
            Espb = int.Parse(v[6]);
        }
    }
}
