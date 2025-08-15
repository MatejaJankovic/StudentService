using System;
using System.Collections.Generic;
using System.Linq;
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

        public Subject? FindById(int id) => _subjects.FirstOrDefault(s => s.Id == id);

        public Subject Add(Subject subject)
        {
            if (subject == null) throw new ArgumentNullException(nameof(subject));
            if (subject.Id == 0) subject.Id = CreateID();

            _subjects.Add(subject);
            _storage.Save(_subjects);
            NotifyObservers();
            return subject;
        }

        public Subject? Update(Subject subject)
        {
            if (subject == null) throw new ArgumentNullException(nameof(subject));
            var old = FindById(subject.Id);
            if (old == null) return null;

            old.id = subject.id;
            old.Name = subject.Name;
            old.Semester = subject.Semester;
            old.YearOfStudy = subject.YearOfStudy;
            old.Espb = subject.Espb;
            old.Professor = subject.Professor;

            _storage.Save(_subjects);
            NotifyObservers();
            return old;
        }

        public Subject? Remove(int id)
        {
            var subj = FindById(id);
            if (subj == null) return null;

            _subjects.Remove(subj);
            _storage.Save(_subjects);
            NotifyObservers();
            return subj;
        }

        public void RemoveProfessor(int subjectId)
        {
            var subj = FindById(subjectId);
            if (subj == null) return;

            subj.Professor = null;
            _storage.Save(_subjects);
            NotifyObservers();
        }
    }
}
