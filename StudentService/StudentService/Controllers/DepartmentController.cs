using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class DepartmentController
    {
        private readonly DepartmentDAO _departments = new();

        public List<Department> All() => _departments.All();
        public Department? FindById(int id) => _departments.FindById(id);
        public Department Add(Department d) => _departments.Add(d);
        public Department? Update(Department d) => _departments.Update(d);
        public Department? Remove(int id) => _departments.Remove(id);

        public void ResolveDepartmentBosses(List<Professor> allProfessors) =>
            _departments.ResolveDepartmentBosses(allProfessors);

        public void Subscribe(IObserver observer) => _departments.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _departments.Unsubscribe(observer);
    }
}
