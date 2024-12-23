using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;

namespace StudentService.Model.DAO;

public class DepartmentDAO
{
    private readonly List<Department> _departments;
    private readonly List<Professor> _professors;
    private ProfessorDAO _professorDAO;
    private readonly Storage<Department> _departmentStorage;
    private readonly Storage<Professor> _professorStorage;

    public Observable DepartmentObservable;
    public DepartmentDAO()
    {
        _departmentStorage = new Storage<Department>("departments.txt");
        _departments = _departmentStorage.Load();
        _professorStorage = new Storage<Professor>("professors.txt");
        _professors = _professorStorage.Load();

        _professorDAO = new ProfessorDAO();
        DepartmentObservable = new Observable();
    }

    private int GenerateDepartmentId()
    {
        if (_departments.Count == 0)
            return 0;
        return _departments[^1].id + 1;
    }
    
    public Department AddDepartment(Department department)
    {
        department.id = GenerateDepartmentId();
        _departments.Add(department);
        _departmentStorage.Save(_departments);
        DepartmentObservable.NotifyObservers();
        return department;
    }

    public Department? UpdateDepartment(Department department)
    {
        Department? oldDepartment = GetDepartmentById(department.Id);
        if (oldDepartment is null)
            return null;
        oldDepartment.departmentCode = department.departmentCode;
        oldDepartment.departmentName = department.departmentName;
        oldDepartment.headOfTheDepartmentID = department.headOfTheDepartmentID;
        if (department.headOfTheDepartment != null)
            oldDepartment.headOfTheDepartment = department.headOfTheDepartment;
        
        _departmentStorage.Save(_departments);
        DepartmentObservable.NotifyObservers();
        return oldDepartment;
    }

    public Department? GetDepartmentById(int id)
    {
        return _departments.Find(d => d.id == id);
    }

    public Department? RemoveDepartment(int id)
    {
        Department? department = GetDepartmentById(id);
        if (department == null) return null;

        if (department.professors.Count != 0 || department.headOfTheDepartmentID != -1)
        {
            System.Console.WriteLine("Cannot remove department that has professor/s or head of the department!");
            Department dep = new Department();
            dep.id = -1;
            return dep;
        }

        _departments.Remove(department);
        _departmentStorage.Save(_departments);
        DepartmentObservable.NotifyObservers();
        return department;
    }

    public void AddProfessorsForDep(List<Professor> professors, int Id)
    {
        _departments.Find(department => department.id == Id)!.professors = professors;
        _departmentStorage.Save(_departments);
    }

    public List<Department> GetAllDepartments()
    {
        return _departments;
    }

    public bool HasDepartmentChief(int departmentId)
    {
        Department dep = GetDepartmentById(departmentId);
        if(dep.headOfTheDepartmentID != -1)
        {
            return true;
        }

        return false;
    }
    public void SetProfessorAsChief(int professorId, int departmentId)
    {
        Professor professor = _professors.Find(p => p.id == professorId);
        Department department = GetDepartmentById(departmentId);
        department.headOfTheDepartment = professor;
        department.headOfTheDepartmentID = professor.id;
        professor.IdOfHeadDepartment = departmentId;
        UpdateDepartment(department);

        Professor? oldProfessor = _professorDAO.FindProfessorById(professor.id);
        oldProfessor.IdOfHeadDepartment = professor.IdOfHeadDepartment;
        _professorDAO.SaveProfessors();
    }

    public void Save()
    {
        _departmentStorage.Save(_departments);
        DepartmentObservable.NotifyObservers();
    }

    public void NotifyObservers()
    {
        DepartmentObservable.NotifyObservers();
    }
}