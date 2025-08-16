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

        public Department Add(Department department) => _departments.Add(department);

        public Department? Remove(int id) => _departments.Remove(id);

        public Department? Update(Department department) => _departments.Update(department);

        public Department? FindById(int id) => _departments.FindById(id);

        public void ResolveDepartmentBosses(List<Professor> allProfessors) => _departments.ResolveDepartmentBosses(allProfessors);

        public void Subscribe(IObserver observer) => _departments.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _departments.Unsubscribe(observer);
    }
}
