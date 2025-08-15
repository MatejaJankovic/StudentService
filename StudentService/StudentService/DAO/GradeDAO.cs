using System.Collections.Generic;
using System.Linq;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class GradeDAO : SubjectNotifier
    {
        private readonly List<Grade> _grades;
        private readonly Storage<Grade> _storage;

        // za resolve veza pri učitavanju
        private readonly StudentDAO _students = new();
        private readonly SubjectDAO _subjects = new();

        public GradeDAO()
        {
            _storage = new Storage<Grade>("grades.txt");
            _grades = _storage.Load();

            // doseta ID-eva ako fale (u tvom fajlu id nije eksplicitno naveden)
            NormalizeIds();
            // resolve referenci
            ResolveRefs();
        }

        private void NormalizeIds()
        {
            int next = _grades.Count == 0 ? 1 : 1;
            for (int i = 0; i < _grades.Count; i++)
            {
                if (_grades[i].Id <= 0) _grades[i].Id = next;
                next++;
            }
        }

        private void ResolveRefs()
        {
            foreach (var g in _grades)
            {
                if (g.Student != null)
                    g.Student = _students.FindById(g.Student.Id);

                if (g.Subject != null)
                    g.Subject = _subjects.FindById(g.Subject.Id);
            }
        }

        private int CreateID() => _grades.Count == 0 ? 1 : _grades.Max(x => x.Id) + 1;

        public List<Grade> All() => _grades;

        public Grade? FindById(int id) => _grades.FirstOrDefault(g => g.Id == id);

        public List<Grade> ForStudent(int studentId)
            => _grades.Where(g => g.Student != null && g.Student.Id == studentId).ToList();

        public Grade Add(Grade g)
        {
            if (g.Id == 0) g.Id = CreateID();

            // refresh referenci na canonical objekte iz DAO sloja
            if (g.Student != null) g.Student = _students.FindById(g.Student.Id);
            if (g.Subject != null) g.Subject = _subjects.FindById(g.Subject.Id);

            _grades.Add(g);
            _storage.Save(_grades);
            NotifyObservers();
            return g;
        }

        public Grade? Update(Grade g)
        {
            var old = FindById(g.Id);
            if (old == null) return null;

            old.ValueOfGrade = g.ValueOfGrade;
            old.ExamDate = g.ExamDate;

            _storage.Save(_grades);
            NotifyObservers();
            return old;
        }

        public Grade? Remove(int id)
        {
            var g = FindById(id);
            if (g == null) return null;

            _grades.Remove(g);
            _storage.Save(_grades);
            NotifyObservers();
            return g;
        }
    }
}
