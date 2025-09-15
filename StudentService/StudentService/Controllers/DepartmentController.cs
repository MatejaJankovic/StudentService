using System.Collections.Generic;
using System.Linq;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class DepartmentController
    {
        private readonly DepartmentDAO _departments = new();
        private readonly ProfessorDAO _professors = new();
        private readonly SubjectDAO _subjects = new();

        public List<Department> All() => _departments.All();
        public Department Add(Department department) => _departments.Add(department);
        public Department? Remove(int id) => _departments.Remove(id);
        public Department? Update(Department department) => _departments.Update(department);
        public Department? FindById(int id) => _departments.FindById(id);

        public void Subscribe(IObserver observer) => _departments.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _departments.Unsubscribe(observer);

        public void ResolveDepartmentBosses(List<Professor> allProfessors) =>
            _departments.ResolveDepartmentBosses(allProfessors);

        public IEnumerable<Professor> GetProfessorsForDepartment(int departmentId) =>
            _professors.All().Where(p => p.Department != null && p.Department.Id == departmentId)
                      .OrderBy(p => p.Surname).ThenBy(p => p.Name);

        public IEnumerable<Subject> GetSubjectsForDepartment(int departmentId)
        {
            var profMap = _professors.All()
                .Where(p => p.Department != null && p.Department.Id == departmentId)
                .ToDictionary(p => p.Id);

            var list = _subjects.All()
                .Where(s => s.Professor != null && profMap.ContainsKey(s.Professor.Id))
                .ToList();

            foreach (var s in list)
                if (s.Professor != null && profMap.TryGetValue(s.Professor.Id, out var full))
                    s.Professor = full;

            return list.OrderBy(s => s.YearOfStudy).ThenBy(s => s.Semester).ThenBy(s => s.Name);
        }

        public string? ValidateBossCandidate(Department dep, Professor p)
        {
            if (p.Department == null || p.Department.Id != dep.Id)
                return "Odabrani profesor ne pripada izabranoj katedri.";

            var title = (p.Title ?? "").Trim().ToLower();
            var allowed = title.Contains("redovni profesor") || title.Contains("vanredni profesor");
            if (!allowed) return "Šef katedre može biti samo redovni ili vanredni profesor.";

            if (p.YearsOfService < 5) return "Kandidat mora imati najmanje 5 godina radnog staža.";

            return null;
        }

        // Vraća (ok, porukaGreške, putanjaFajlaNaKojiJeSnimljeno)
        public (bool ok, string error, string savedAt) SetDepartmentBoss(int departmentId, int professorId)
        {
            var dep = _departments.FindById(departmentId);
            if (dep is null) return (false, "Katedra nije pronađena.", "");

            var prof = _professors.FindById(professorId);
            if (prof is null) return (false, "Profesor nije pronađen.", "");

            var err = ValidateBossCandidate(dep, prof);
            if (err != null) return (false, err, "");

            return _departments.SetBoss(departmentId, prof);
        }
    }
}
