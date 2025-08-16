using System;
using System.Collections.Generic;
using System.Linq;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class GradeController
    {
        private readonly GradeDAO _grades = new();

        public List<Grade> All() => _grades.All();

        public Grade Add(Student student, Subject subject, int value, DateOnly date) =>
            _grades.Add(student, subject, value, date);

        public Grade Add(Grade grade) => _grades.Add(grade);

        public Grade? Remove(int id) => _grades.Remove(id);

        public Grade? Change(Grade grade) => _grades.Change(grade);

        public Grade? FindById(int id) => _grades.FindById(id);

        public List<Grade> ForStudent(int studentId) =>
            _grades.All().Where(g => g.Student.Id == studentId).ToList();

        public void Subscribe(IObserver observer) => _grades.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _grades.Unsubscribe(observer);
    }
}
