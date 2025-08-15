using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controller
{
    public class GradeController
    {
        private readonly GradeDAO _dao = new();

        public List<Grade> All() => _dao.All();
        public Grade? FindById(int id) => _dao.FindById(id);
        public List<Grade> ForStudent(int studentId) => _dao.ForStudent(studentId);

        public Grade Add(Grade g) => _dao.Add(g);
        public Grade? Update(Grade g) => _dao.Update(g);
        public Grade? Remove(int id) => _dao.Remove(id);

        public void Subscribe(IObserver obs) => _dao.Subscribe(obs);
    }
}
