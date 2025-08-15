using System.Collections.Generic;
using System.Linq;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class ProfessorDAO : SubjectNotifier
    {
        private readonly List<Professor> _professors;
        private readonly Storage<Professor> _storage;

        public ProfessorDAO()
        {
            _storage = new Storage<Professor>("professors.txt");
            _professors = _storage.Load();
        }

        private int CreateID() => _professors.Count == 0 ? 1 : _professors[^1].Id + 1;

        public List<Professor> All() => _professors;

        public Professor? FindById(int id) => _professors.FirstOrDefault(p => p.Id == id);

        public Professor Add(Professor p)
        {
            if (p.Id == 0) p.Id = CreateID();
            _professors.Add(p);
            _storage.Save(_professors);
            NotifyObservers();
            return p;
        }

        public Professor? Update(Professor p)
        {
            var old = FindById(p.Id);
            if (old == null) return null;

            old.Surname = p.Surname;
            old.Name = p.Name;
            old.DateOfBirth = p.DateOfBirth;
            old.Address = p.Address;     // ⬅️ Adress ➜ Address
            old.PhoneNumber = p.PhoneNumber;
            old.Email = p.Email;
            old.SocSecNum = p.SocSecNum;
            old.Title = p.Title;
            old.YearsOfService = p.YearsOfService;
            old.Department = p.Department;

            _storage.Save(_professors);
            NotifyObservers();
            return old;
        }

        public Professor? Remove(int id)
        {
            var p = FindById(id);
            if (p == null) return null;

            _professors.Remove(p);
            _storage.Save(_professors);
            NotifyObservers();
            return p;
        }

        public void AddSubject(int professorId, Subject subject)
        {
            var p = FindById(professorId);
            if (p == null || subject == null) return;

            if (!p.Subjects.Any(s => s.Id == subject.Id))
            {
                p.Subjects.Add(subject);
                _storage.Save(_professors);
                NotifyObservers();
            }
        }

        public void RemoveSubject(int professorId, int subjectId)
        {
            var p = FindById(professorId);
            if (p == null) return;

            var subj = p.Subjects.FirstOrDefault(s => s.Id == subjectId);
            if (subj != null)
            {
                p.Subjects.Remove(subj);
                _storage.Save(_professors);
                NotifyObservers();
            }
        }
    }
}
