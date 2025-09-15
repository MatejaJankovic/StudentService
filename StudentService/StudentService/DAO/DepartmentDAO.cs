using System.Collections.Generic;
using System.IO;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class DepartmentDAO : SubjectNotifier
    {
        private readonly List<Department> _departments;
        private readonly Storage<Department> _storage;

        public DepartmentDAO()
        {
            _storage = new Storage<Department>("departments.txt");
            _departments = _storage.Load();
        }

        private int CreateID() => _departments.Count == 0 ? 1 : _departments[^1].Id + 1;

        public List<Department> All() => _departments;

        public Department? FindById(int id) => _departments.Find(d => d.Id == id);

        public Department Add(Department d)
        {
            d.Id = CreateID();
            _departments.Add(d);
            _storage.Save(_departments);
            NotifyObservers();
            return d;
        }

        public Department? Update(Department d)
        {
            var old = FindById(d.Id);
            if (old is null) return null;

            old.DepartmentID = d.DepartmentID;
            old.DepartmentName = d.DepartmentName;
            old.DepartmentBoss = d.DepartmentBoss;

            _storage.Save(_departments);
            NotifyObservers();
            return old;
        }

        public Department? Remove(int id)
        {
            var d = FindById(id);
            if (d is null) return null;

            _departments.Remove(d);
            _storage.Save(_departments);
            NotifyObservers();
            return d;
        }

        public void ResolveDepartmentBosses(List<Professor> allProfessors)
        {
            foreach (var dep in _departments)
                dep.ResolveDepartmentBoss(allProfessors);

            NotifyObservers();
        }

        // >>> KLJUČNO: direktno postavljanje šefa i snimanje na disk.
        public (bool ok, string error, string savedAt) SetBoss(int departmentId, Professor boss)
        {
            var dep = FindById(departmentId);
            if (dep is null) return (false, "Katedra nije pronađena.", "");

            dep.DepartmentBoss = boss;          // postavi u modelu
            _storage.Save(_departments);        // trajno snimi u departments.txt
            NotifyObservers();

            // Vrati apsolutnu putanju da možeš proveriti gde je snimljeno
            var path = Path.GetFullPath("departments.txt");
            return (true, "", path);
        }
    }
}
