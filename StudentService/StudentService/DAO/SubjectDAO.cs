using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class SubjectDAO : SubjectNotifier
    {
        private readonly List<Subject> _subjects;
        private readonly Storage<Subject> _storage;

        public SubjectDAO()
        {
            _storage = new Storage<Subject>("subjects.txt");
            _subjects = _storage.Load();
        }

        private int CreateID() => _subjects.Count == 0 ? 1 : _subjects[^1].Id + 1;

        public List<Subject> All() => _subjects;

        public Subject? FindById(int id) => _subjects.Find(s => s.Id == id);

        public Subject Add(Subject subject)
        {
            subject.Id = CreateID();
            NormalizeSemester(subject);
            _subjects.Add(subject);
            _storage.Save(_subjects);
            NotifyObservers();
            return subject;
        }

        public Subject? Update(Subject subject)
        {
            var old = FindById(subject.Id);
            if (old is null) return null;

            old.id = subject.id;
            old.Name = subject.Name;
            old.Semester = subject.Semester;
            old.YearOfStudy = subject.YearOfStudy;
            old.Professor = subject.Professor;
            old.Espb = subject.Espb;

            NormalizeSemester(old);
            _storage.Save(_subjects);
            NotifyObservers();
            return old;
        }

        public Subject? Remove(int id)
        {
            var s = FindById(id);
            if (s is null) return null;

            _subjects.Remove(s);
            _storage.Save(_subjects);
            NotifyObservers();
            return s;
        }

        public void RemoveProfessor(int subjectId)
        {
            var s = FindById(subjectId);
            if (s is null) return;

            s.Professor = null;
            _storage.Save(_subjects);
            NotifyObservers();
        }

        private static void NormalizeSemester(Subject s)
        {
            if (s.Semester == "0") s.Semester = "Zimski";
            else if (s.Semester == "1") s.Semester = "Letnji";
        }
    }
}
