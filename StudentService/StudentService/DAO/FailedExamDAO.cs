using System;
using System.Collections.Generic;
using System.Linq;
using StudentService.Model;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class FailedExamDAO
    {
        private readonly Storage<FailedExam> _storage = new("failedExams.txt");
        private readonly List<FailedExam> _items;

        public FailedExamDAO()
        {
            _items = _storage.Load();

            NormalizeIdsIfNeeded();
        }

        public List<FailedExam> All() => new List<FailedExam>(_items);

        public FailedExam? FindById(int id) => _items.FirstOrDefault(x => x.Id == id);

        public List<FailedExam> ForStudent(int studentId) =>
            _items.Where(x => x.Student != null && x.Student.Id == studentId).ToList();

        public FailedExam Add(Student student, Subject subject)
        {
            var fe = new FailedExam(student, subject)
            {
                Id = NextId()
            };

            _items.Add(fe);
            _storage.Save(_items);
            return fe;
        }

        public void Remove(int id)
        {
            var idx = _items.FindIndex(x => x.Id == id);
            if (idx >= 0)
            {
                _items.RemoveAt(idx);
                _storage.Save(_items);
            }
        }

        public void ResolveReferences(Func<int, Student?> findStudent,
                                      Func<int, Subject?> findSubject)
        {
            foreach (var fe in _items)
            {
                if (fe.Student != null)
                {
                    var s = findStudent(fe.Student.Id);
                    if (s != null) fe.Student = s;
                }

                if (fe.Subject != null)
                {
                    var subj = findSubject(fe.Subject.Id);
                    if (subj != null) fe.Subject = subj;
                }
            }
        }

        private int NextId()
        {
            var max = _items.Count == 0 ? 0 : _items.Max(x => x.Id);
            return max + 1;
        }

        private void NormalizeIdsIfNeeded()
        {
            if (_items.Any(x => x.Id <= 0))
            {
                int next = NextId();
                foreach (var fe in _items)
                {
                    if (fe.Id <= 0)
                    {
                        fe.Id = next++;
                    }
                }
                _storage.Save(_items);
            }
        }
    }
}
