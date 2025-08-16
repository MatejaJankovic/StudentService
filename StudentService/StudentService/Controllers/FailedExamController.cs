using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;

namespace StudentService.Controllers
{
    public class FailedExamController
    {
        private readonly FailedExamDAO _dao = new();

        public List<FailedExam> All() => _dao.All();

        public FailedExam? FindByID(int id) => _dao.FindById(id);

        public List<FailedExam> getFaieldExamsForStudent(int studentId) => _dao.ForStudent(studentId);

        public FailedExam Add(Student student, Subject subject) => _dao.Add(student, subject);

        public void Remove(int id) => _dao.Remove(id);

        public void ResolveReferences(
            System.Func<int, Student?> findStudent,
            System.Func<int, Subject?> findSubject) =>
            _dao.ResolveReferences(findStudent, findSubject);
    }
}
