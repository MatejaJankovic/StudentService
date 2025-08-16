using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class SubjectController
    {
        private readonly SubjectDAO _subjects = new();

        public List<Subject> All() => _subjects.All();

        public Subject Add(Subject subject) => _subjects.Add(subject);

        public Subject? Remove(int id) => _subjects.Remove(id);

        public Subject? Update(Subject subject) => _subjects.Update(subject);

        public Subject? FindById(int id) => _subjects.FindById(id);

        public void RemoveProfessor(int subjectId) => _subjects.RemoveProfessor(subjectId);

        public void Subscribe(IObserver observer) => _subjects.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _subjects.Unsubscribe(observer);
    }
}
