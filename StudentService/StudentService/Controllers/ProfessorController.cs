using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controller
{
    public class ProfessorController
    {
        private readonly ProfessorDAO _dao = new();

        public List<Professor> All() => _dao.All();
        public Professor? FindById(int id) => _dao.FindById(id);
        public Professor Add(Professor p) => _dao.Add(p);
        public Professor? Update(Professor p) => _dao.Update(p);
        public Professor? Remove(int id) => _dao.Remove(id);

        public void AddSubject(int professorId, Subject subject) => _dao.AddSubject(professorId, subject);
        public void RemoveSubject(int professorId, int subjectId) => _dao.RemoveSubject(professorId, subjectId);

        public void Subscribe(IObserver obs) => _dao.Subscribe(obs);
    }
}
