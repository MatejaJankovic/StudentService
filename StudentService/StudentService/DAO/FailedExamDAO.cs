using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class FailedExamsDAO : SubjectNotifier
    {
        private readonly List<FailedExam> _failed;
        private readonly Storage<FailedExam> _storage;
        private readonly StudentDAO _studentDAO;
        private readonly SubjectDAO _subjectDAO;

        public FailedExamsDAO(StudentDAO studentDAO, SubjectDAO subjectDAO)
        {
            _storage = new Storage<FailedExam>("failed_exams.txt");
            _failed = _storage.Load();

            _studentDAO = studentDAO;
            _subjectDAO = subjectDAO;
        }

        public FailedExamsDAO() : this(new StudentDAO(), new SubjectDAO()) { }

        private int CreateID() => _failed.Count == 0 ? 1 : _failed[^1].Id + 1;

        public List<FailedExam> All() => _failed;

        public FailedExam Add(Student student, Subject subject)
        {
            var fe = new FailedExam(student, subject) { Id = CreateID() };
            _failed.Add(fe);
            _storage.Save(_failed);
            NotifyObservers();
            return fe;
        }

        public FailedExam? FindById(int id) => _failed.Find(f => f.Id == id);

        public FailedExam? Remove(int id)
        {
            var fe = FindById(id);
            if (fe is null) return null;

            _failed.Remove(fe);
            _storage.Save(_failed);
            NotifyObservers();
            return fe;
        }

        public List<FailedExam> GetForStudent(int studentId)
        {
            return _failed.Where(f => f.Student.Id == studentId)
                          .Select(f => new FailedExam
                          {
                              Id = f.Id,
                              Student = _studentDAO.FindById(f.Student.Id)!,
                              Subject = _subjectDAO.FindById(f.Subject.Id)!
                          })
                          .ToList();
        }
    }
}
