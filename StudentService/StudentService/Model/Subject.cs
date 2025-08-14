using StudentService.Serialization;
using System;
using System.Collections.Generic;

namespace StudentService.Model
{
    public class Subject : ISerializable
    {
        public int Id { get; set; }
        public string id { get; set; }
        public string Name { get; set; }
        public string Semester { get; set; }
        public int YearOfStudy { get; set; }
        public Professor Professor { get; set; }
        public int Espb { get; set; }

        public List<Student> StudentsPassed { get; set; }
        public List<Student> StudentsFailled { get; set; }

        public Subject()
        {
            StudentsPassed = new List<Student>();
            StudentsFailled = new List<Student>();
        }

        public Subject(int id, string name, string semester, int yearOfStudy, Professor professor, int points, List<Student> studentsPassed, List<Student> studentsFailled)
        {
            Id = id;
            Name = name;
            Semester = semester;
            YearOfStudy = yearOfStudy;
            Professor = professor;
            Espb = points;
            StudentsPassed = studentsPassed ?? new List<Student>();
            StudentsFailled = studentsFailled ?? new List<Student>();
        }

        public Subject(string idd, string name, int points, Professor profesor, string semester, int year)
        {
            id = idd;
            Name = name;
            Espb = points;
            Professor = profesor;
            Semester = semester;
            YearOfStudy = year;
            StudentsPassed = new List<Student>();
            StudentsFailled = new List<Student>();
        }

        public string[] ToCSV()
        {
            var professorId = Professor != null ? Professor.Id.ToString() : "";
            return new[]
            {
                Id.ToString(),
                id ?? "",
                Name ?? "",
                Semester ?? "",
                YearOfStudy.ToString(),
                professorId,
                Espb.ToString(),
            };
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 7)
                throw new ArgumentException("Invalid CSV for Subject");

            Id = int.Parse(values[0]);
            id = values[1];
            Name = values[2];
            Semester = values[3];
            YearOfStudy = int.Parse(values[4]);
            Professor = string.IsNullOrWhiteSpace(values[5]) ? null : new Professor { Id = int.Parse(values[5]) };
            Espb = int.Parse(values[6]);
        }
    }
}
