using System;
using System.Collections.Generic;
using System.Linq;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class GradeDAO : SubjectNotifier
    {
        private readonly List<Grade> _grades;
        private readonly Storage<Grade> _storage;
        private readonly StudentDAO _students;
        private readonly SubjectDAO _subjects;

        public GradeDAO()
        {
            _storage = new Storage<Grade>("grades.txt");
            _grades = _storage.Load();            
            _students = new StudentDAO();
            _subjects = new SubjectDAO();
            ResolveReferences();                  
        }

        private void ResolveReferences()
        {
            foreach (var g in _grades)
            {
                if (g.Student != null)
                {
                    var s = _students.FindById(g.Student.Id);
                    if (s != null) g.Student = s;
                }
                if (g.Subject != null)
                {
                    var sub = _subjects.FindById(g.Subject.Id);
                    if (sub != null) g.Subject = sub;
                }
            }
        }

        private int CreateId() => _grades.Count == 0 ? 1 : _grades[^1].Id + 1;

        public List<Grade> All() => _grades;

        public Grade? FindById(int id) => _grades.FirstOrDefault(g => g.Id == id);

        public Grade Add(Grade grade)
        {
            if (grade == null) throw new ArgumentNullException(nameof(grade));
            if (grade.Id == 0) grade.Id = CreateId();
            if (grade.Student != null)
            {
                var s = _students.FindById(grade.Student.Id);
                if (s != null) grade.Student = s;
            }
            if (grade.Subject != null)
            {
                var subj = _subjects.FindById(grade.Subject.Id);
                if (subj != null) grade.Subject = subj;
            }

            _grades.Add(grade);
            _storage.Save(_grades);
            NotifyObservers();
            return grade;
        }

        public Grade Add(Student student, Subject subject, int value, DateOnly date)
        {
            var grade = new Grade
            {
                Id = CreateId(),
                Student = student,
                Subject = subject,
                ValueOfGrade = value,
                ExamDate = date
            };

            _grades.Add(grade);
            _storage.Save(_grades);
            NotifyObservers();
            return grade;
        }

        public Grade? Update(Grade grade)
        {
            var old = FindById(grade.Id);
            if (old == null) return null;

            old.Student = grade.Student ?? old.Student;
            old.Subject = grade.Subject ?? old.Subject;
            old.ValueOfGrade = grade.ValueOfGrade;
            old.ExamDate = grade.ExamDate;

            _storage.Save(_grades);
            NotifyObservers();
            return old;
        }

        public Grade? Remove(int id)
        {
            var g = FindById(id);
            if (g == null) return null;

            _grades.Remove(g);
            _storage.Save(_grades);
            NotifyObservers();
            return g;
        }
    }
}
