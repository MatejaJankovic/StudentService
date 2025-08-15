using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controller
{
    public class SubjectController
    {
        private readonly SubjectDAO _dao = new();

        public List<Subject> All() => _dao.All();
        public Subject? FindById(int id) => _dao.FindById(id);
        public Subject Add(Subject s) => _dao.Add(s);
        public Subject? Update(Subject s) => _dao.Update(s);
        public Subject? Remove(int id) => _dao.Remove(id);
        public void RemoveProfessor(int subjectId) => _dao.RemoveProfessor(subjectId);

        public void Subscribe(IObserver obs) => _dao.Subscribe(obs);
    }
}
