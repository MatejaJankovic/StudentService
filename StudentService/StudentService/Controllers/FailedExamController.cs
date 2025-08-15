using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controller
{
    public class FailedExamController
    {
        private readonly FailedExamDAO _dao = new();

        public List<FailedExam> All() => _dao.All();
        public FailedExam? FindById(int id) => _dao.FindById(id);
        public List<FailedExam> ForStudent(int studentId) => _dao.ForStudent(studentId);

        public FailedExam Add(FailedExam fe) => _dao.Add(fe);
        public FailedExam Add(Student s, Subject subj) => _dao.Add(s, subj);
        public FailedExam? Remove(int id) => _dao.Remove(id);

        public void Subscribe(IObserver obs) => _dao.Subscribe(obs);
    }
}
