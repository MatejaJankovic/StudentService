using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controller
{
    public class StudentController
    {
        private readonly StudentDAO _dao = new();

        public List<Student> All() => _dao.All();
        public Student? FindById(int id) => _dao.FindById(id);
        public Student Add(Student s) => _dao.Add(s);
        public Student? Update(Student s) => _dao.Update(s);
        public Student? Remove(int id) => _dao.Remove(id);

        public void Subscribe(IObserver obs) => _dao.Subscribe(obs);
    }
}
