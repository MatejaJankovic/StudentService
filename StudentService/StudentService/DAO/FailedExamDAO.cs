using System.Collections.Generic;
using System.Linq;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class FailedExamDAO : SubjectNotifier
    {
        private readonly List<FailedExam> _failed;
        private readonly Storage<FailedExam> _storage;

        private readonly StudentDAO _students = new();
        private readonly SubjectDAO _subjects = new();

        public FailedExamDAO()
        {
            _storage = new Storage<FailedExam>("failedExams.txt");
            _failed = _storage.Load();

            NormalizeIds();
            ResolveRefs();
        }

        private void NormalizeIds()
        {
            int next = 1;
            foreach (var fe in _failed)
            {
                if (fe.Id <= 0) fe.Id = next;
                next++;
            }
        }

        private void ResolveRefs()
        {
            foreach (var fe in _failed)
            {
                if (fe.Student != null)
                    fe.Student = _students.FindById(fe.Student.Id);

                if (fe.Subject != null)
                    fe.Subject = _subjects.FindById(fe.Subject.Id);
            }
        }

        private int CreateID() => _failed.Count == 0 ? 1 : _failed.Max(x => x.Id) + 1;

        public List<FailedExam> All() => _failed;

        public FailedExam? FindById(int id) => _failed.FirstOrDefault(x => x.Id == id);

        public List<FailedExam> ForStudent(int studentId)
            => _failed.Where(x => x.Student != null && x.Student.Id == studentId).ToList();

        public FailedExam Add(FailedExam fe)
        {
            if (fe.Id == 0) fe.Id = CreateID();

            if (fe.Student != null) fe.Student = _students.FindById(fe.Student.Id);
            if (fe.Subject != null) fe.Subject = _subjects.FindById(fe.Subject.Id);

            _failed.Add(fe);
            _storage.Save(_failed);
            NotifyObservers();
            return fe;
        }

        public FailedExam Add(Student s, Subject subj)
            => Add(new FailedExam { Student = s, Subject = subj });

        public FailedExam? Remove(int id)
        {
            var fe = FindById(id);
            if (fe == null) return null;

            _failed.Remove(fe);
            _storage.Save(_failed);
            NotifyObservers();
            return fe;
        }
    }
}
