using StudentService.Model;
using StudentService.Storage;

namespace StudentService.DAO;

public class DepartmentDAO
{
    private readonly List<Department> _departments;
    private readonly Storage<Department> _storage;


    public DepartmentDAO()
    {
        _storage = new Storage<Department>("departments.txt");
        _departments = _storage.Load();
    }

    private int GenerateId()
    {
        if (_departments.Count == 0) return 0;
        return _departments[^1].departmentID + 1;
    }

    public Department AddDepartment(Department department)
    {
        department.departmentID = GenerateId();
        _departments.Add(department);
        _storage.Save(_departments);
        return department;
    }

    public Department? UpdateDepartment(Department department)
    {
        Department? oldDepartment = GetDepartmentById(department.departmentID);
        if (oldDepartment is null) return null;

        oldDepartment.departmentID = department.departmentID;
        oldDepartment.departmentName = department.departmentName;   
        oldDepartment.headOfTheDepartment = department.headOfTheDepartment;
        oldDepartment.professors = department.professors;   

        _storage.Save(_departments);
        return oldDepartment;
    }

    public Department? RemoveDepartment(int id)
    {
        Department? department = GetDepartmentById(id);
        if (department == null) return null;

        _departments.Remove(department);
        _storage.Save(_departments);
        return department;
    }

    private Department? GetDepartmentById(int id)
    {
        return _departments.Find(v => v.departmentID == id);
    }

    public List<Department> GetAllDepartments()
    {
        return _departments;
    }
}
