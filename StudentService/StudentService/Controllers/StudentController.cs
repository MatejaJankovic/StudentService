using System.Collections.Generic;
using System.Linq;
using StudentService.Controllers;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class StudentController
    {
        private readonly StudentDAO _students = new();

        public List<Student> All() => _students.All();

        public Student Add(Student student) => _students.Add(student);

        public Student? Remove(int id) => _students.Remove(id);

        public Student? Update(Student student) => _students.Update(student);

        public Student? FindById(int id) => _students.FindById(id);

        public void Subscribe(IObserver observer) => _students.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _students.Unsubscribe(observer);

        public List<Grade> PassedGrades(int studentId, GradeController grades) => grades.All().Where(g => g.Student.Id == studentId).ToList();

        public List<FailedExam> FailedExams(int studentId, FailedExamController failed) => failed.All().Where(f => f.Student.Id == studentId).ToList();
    }
}
