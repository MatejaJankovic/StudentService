using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class StudentDAO : SubjectNotifier
    {
        private readonly List<Student> _students;
        private readonly Storage<Student> _storage;

        public StudentDAO()
        {
            _storage = new Storage<Student>("students.txt");
            _students = _storage.Load();
        }

        private int CreateID() => _students.Count == 0 ? 1 : _students[^1].Id + 1;

        public List<Student> All() => _students;

        public Student? FindById(int id) => _students.Find(s => s.Id == id);

        public Student Add(Student s)
        {
            s.Id = CreateID();
            _students.Add(s);
            _storage.Save(_students);
            NotifyObservers();
            return s;
        }

        public Student? Update(Student s)
        {
            var old = FindById(s.Id);
            if (old is null) return null;

            old.Name = s.Name;
            old.Surname = s.Surname;
            old.BDate = s.BDate;
            old.Address = s.Address;
            old.PhoneNumber = s.PhoneNumber;
            old.Email = s.Email;
            old.Index = s.Index;
            old.CurrentYear = s.CurrentYear;
            old.Status = s.Status;

            _storage.Save(_students);
            NotifyObservers();
            return old;
        }

        public Student? Remove(int id)
        {
            var s = FindById(id);
            if (s is null) return null;

            _students.Remove(s);
            _storage.Save(_students);
            NotifyObservers();
            return s;
        }
    }
}
