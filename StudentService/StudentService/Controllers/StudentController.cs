using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class StudentController
    {
        private readonly StudentDAO _studentDAO = new();

        public List<Student> All() => _studentDAO.All();

        public Student Add(Student s)
        {
            if (s is null) throw new ArgumentNullException(nameof(s));
            return _studentDAO.Add(s);
        }

        public Student? Update(Student s)
        {
            if (s is null) throw new ArgumentNullException(nameof(s));
            return _studentDAO.Update(s);
        }

        public Student? Remove(int id) => _studentDAO.Remove(id);

        public Student? FindById(int id) => _studentDAO.FindById(id);

        public void Subscribe(IObserver observer) => _studentDAO.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _studentDAO.Unsubscribe(observer);
    }
}
