using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class ProfessorController
    {
        private readonly ProfessorDAO _professors = new();

        public List<Professor> All() => _professors.All();

        public Professor Add(Professor professor) => _professors.Add(professor);

        public Professor? Remove(int id) => _professors.Remove(id);

        public Professor? Update(Professor professor) => _professors.Update(professor);

        public Professor? FindById(int id) => _professors.FindById(id);

        public void AddSubject(int professorId, Subject subject) =>
            _professors.AddSubject(professorId, subject);

        public void RemoveSubject(int professorId, int subjectId) =>
            _professors.RemoveSubject(professorId, subjectId);

        public void Subscribe(IObserver observer) => _professors.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _professors.Unsubscribe(observer);
    }
}
