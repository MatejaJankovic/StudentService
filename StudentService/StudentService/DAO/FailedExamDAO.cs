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
        }

        public List<FailedExam> All() => new List<FailedExam>(_items);

        public FailedExam? FindById(int id) => _items.FirstOrDefault(x => x.Id == id);

        public List<FailedExam> ForStudent(int studentId) =>
            _items.Where(x => x.Student != null && x.Student.Id == studentId).ToList();

        public FailedExam Add(Student student, Subject subject)
        {
            var fe = new FailedExam
            {
                Id = NextId(),
                Student = student,
                Subject = subject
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

        private int NextId() => _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1;

        public void ResolveReferences(
            System.Func<int, Student?> findStudent,
            System.Func<int, Subject?> findSubject)
        {
            foreach (var fe in _items)
            {
                if (fe.Student != null)
                    fe.Student = findStudent(fe.Student.Id)!; 

                if (fe.Subject != null)
                    fe.Subject = findSubject(fe.Subject.Id)!;  
            }
        }
    }
}
