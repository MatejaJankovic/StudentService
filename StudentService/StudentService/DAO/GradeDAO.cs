using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class GradeDAO : SubjectNotifier
    {
        private readonly List<Grade> _grades;
        private readonly Storage<Grade> _storage;
        private readonly StudentDAO _studentDAO;
        private readonly SubjectDAO _subjectDAO;

        public GradeDAO(StudentDAO studentDAO, SubjectDAO subjectDAO)
        {
            _storage = new Storage<Grade>("grades.txt");
            _grades = _storage.Load();

            _studentDAO = studentDAO;
            _subjectDAO = subjectDAO;
        }

        public GradeDAO() : this(new StudentDAO(), new SubjectDAO()) { }

        private int CreateID() => _grades.Count == 0 ? 1 : _grades[^1].Id + 1;

        public List<Grade> All() => _grades;

        public Grade Add(Student student, Subject subject, int value, DateOnly? examDate)
        {
            var g = new Grade(student, subject)
            {
                Id = CreateID(),
                ValueOfGrade = value,
                ExamDate = examDate
            };

            _grades.Add(g);
            _storage.Save(_grades);
            NotifyObservers();
            return g;
        }

        public Grade? FindById(int id) => _grades.Find(g => g.Id == id);

        public Grade? Update(Grade grade)
        {
            var old = FindById(grade.Id);
            if (old is null) return null;

            old.ValueOfGrade = grade.ValueOfGrade;
            old.ExamDate = grade.ExamDate;

            _storage.Save(_grades);
            NotifyObservers();
            return old;
        }

        public Grade? Remove(int id)
        {
            var g = FindById(id);
            if (g is null) return null;

            _grades.Remove(g);
            _storage.Save(_grades);
            NotifyObservers();
            return g;
        }

        public List<Grade> GetForStudent(int studentId)
        {
            return _grades.Where(g => g.Student.Id == studentId)
                          .Select(g => new Grade
                          {
                              Id = g.Id,
                              ValueOfGrade = g.ValueOfGrade,
                              ExamDate = g.ExamDate,
                              Student = _studentDAO.FindById(g.Student.Id)!,
                              Subject = _subjectDAO.FindById(g.Subject.Id)!
                          })
                          .ToList();
        }
    }
}
