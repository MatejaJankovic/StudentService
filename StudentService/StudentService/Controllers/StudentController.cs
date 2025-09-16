using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class StudentController
    {
        private readonly StudentDAO _studentDAO = new();

        public List<Student> All()
        {
            var students = _studentDAO.All();

            var gradeDAO = new GradeDAO();
            var subjectDAO = new SubjectDAO();

            var stuById = students.ToDictionary(s => s.Id);
            var subById = subjectDAO.All().ToDictionary(s => s.Id);

            foreach (var s in students) s.PassedExams.Clear();

            foreach (var g in gradeDAO.All())
            {
                if (g.Student == null) continue;
                if (!stuById.TryGetValue(g.Student.Id, out var stu)) continue;

                Subject? subj = null;
                if (g.Subject != null) subById.TryGetValue(g.Subject.Id, out subj);

                var gradeCopy = new Grade(stu, subj ?? g.Subject!, g.ValueOfGrade, g.ExamDate)
                {
                    Id = g.Id
                };
                stu.PassedExams.Add(gradeCopy);
            }

            foreach (var s in students)
            {
                if (s.PassedExams.Count == 0)
                    s.AvgGrade = 0;
                else
                    s.AvgGrade = Math.Round(s.PassedExams.Average(x => x.ValueOfGrade), 2);
            }

            return students;
        }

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
