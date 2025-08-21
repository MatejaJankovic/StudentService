using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class GradeController
    {
        private readonly GradeDAO _gradeDAO = new();
        private readonly StudentDAO _studentDAO = new();
        private readonly SubjectDAO _subjectDAO = new();

        public List<Grade> All() => _gradeDAO.All();

        public Grade Add(Student student, Subject subject, int valueOfGrade, DateOnly examDate)
        {
            if (student is null) throw new ArgumentNullException(nameof(student));
            if (subject is null) throw new ArgumentNullException(nameof(subject));

            var g = new Grade(student, subject, valueOfGrade, examDate);
            return _gradeDAO.Add(g);
        }

        public Grade Add(int studentId, int subjectId, int valueOfGrade, DateOnly examDate)
        {
            var student = _studentDAO.FindById(studentId)
                          ?? throw new ArgumentException("Student not found", nameof(studentId));
            var subject = _subjectDAO.FindById(subjectId)
                          ?? throw new ArgumentException("Subject not found", nameof(subjectId));

            return Add(student, subject, valueOfGrade, examDate);
        }

        public Grade? Update(Grade grade)
        {
            if (grade is null) throw new ArgumentNullException(nameof(grade));
            return _gradeDAO.Update(grade);
        }

        public Grade? Remove(int id) => _gradeDAO.Remove(id);

        public Grade? FindById(int id) => _gradeDAO.FindById(id);

        public List<Grade> ForStudent(int studentId) =>
            _gradeDAO.All().Where(g => g.Student?.Id == studentId).ToList();

        public void Subscribe(IObserver observer) => _gradeDAO.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _gradeDAO.Unsubscribe(observer);
    }
}
