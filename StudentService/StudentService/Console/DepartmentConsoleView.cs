using StudentService.Model.DAO;
using StudentService.Model;

namespace StudentService.Console;

public class DepartmentConsoleView
{
    private readonly DepartmentDAO _departmentDAO;

    public DepartmentConsoleView(DepartmentDAO departmentDAO)
    {
        _departmentDAO = departmentDAO;
    }

    private Department InputDepartment(ProfessorDAO professorDAO)
    {
        System.Console.WriteLine("DEPARTMENT\nEnter department code: ");
        string code = ConsoleViewUtils.SafeInputString("department code");

        System.Console.WriteLine("Enter name: ");
        string name = ConsoleViewUtils.SafeInputString("name");

        System.Console.Write("Enter head id (-1 = noHead");
        List<int> ids = new List<int>();
        foreach (Professor p in professorDAO.GetAllProfessors())
        {
            if (p.IdOfHeadDepartment == -1)
            {
                ids.Add(p.id);
            }
        }
        
        if (ids.Count > 0)
            System.Console.Write(" or ");
        for (int i = 0; i < ids.Count - 1; i++)
        {
            System.Console.Write($"{ids[i]}, ");
        }
        System.Console.Write($"{ids[^1]}): ");
        
        int headID = ConsoleViewUtils.SafeInputInt();
        if (headID != -1)
        {
            while (professorDAO.GetAllProfessors().Find(p => p.id == headID) == null || ids.Contains(headID) == false)
            {
                System.Console.WriteLine("Not a valid head ID. Try again: ");
                headID = ConsoleViewUtils.SafeInputInt();
                if (headID == -1)
                    return new Department(code, name, headID);
            }
            
            Professor prof = professorDAO.GetAllProfessors().Find(p => p.id == headID)!;
            Department dep = new Department(code, name, headID);
            prof.IdOfHeadDepartment = dep.id;
            dep.headOfTheDepartment = prof;
            return dep;
        }
        return new Department(code, name, headID);
    }

    private void AddDepartment(ProfessorDAO professorDAO)
    {
        Department department = InputDepartment(professorDAO);
        _departmentDAO.AddDepartment(department);
        System.Console.WriteLine("Department added");
    }
    
    private void UpdateDepartment(ProfessorDAO professorDAO)
    {
        int id = InputId();
        Department department = InputDepartment(professorDAO);
        department.id = id;
        Department? updatedDepartment = _departmentDAO.UpdateDepartment(department);
        if (updatedDepartment == null)
        {
            System.Console.WriteLine("Department not found");
            return;
        }
        
        System.Console.WriteLine("Department updated");
    }

    private int InputId()
    {
        System.Console.WriteLine("Enter department ID: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void RemoveDepartment()
    {
        int id = InputId();
        Department? removedDepartment = _departmentDAO.RemoveDepartment(id);
        if (removedDepartment != null && removedDepartment.id == -1)
            return;
        if (removedDepartment is null)
        {
            System.Console.WriteLine("Department not found");
            return;
        }
        
        System.Console.WriteLine("Department removed");
    }

    private void ShowAllDepartments()
    {
        PrintDepartments(_departmentDAO.GetAllDepartments());
    }

    private void PrintDepartments(List<Department> departments)
    {
        System.Console.WriteLine("Departments: ");
        string header = $"DepCode {"",3} | Name {"",3} | Chief {"",2}";
        System.Console.WriteLine(header);
        foreach (Department d in departments)
            System.Console.WriteLine(d);
    }
    public void RunMenu(ProfessorDAO professorDAO)
    {
        while (true)
        {
            ShowMenu();
            string userInput = System.Console.ReadLine() ?? "0";
            if (userInput == "0") break;
            HandleMenuInput(userInput, professorDAO);
        }
    }
    
    private void HandleMenuInput(string input, ProfessorDAO professorDAO)
    {
        switch (input)
        {
            case "1":
                ShowAllDepartments();
                break;
            case "2":
                AddDepartment(professorDAO);
                break;
            case "3":
                UpdateDepartment(professorDAO);
                break;
            case "4":
                RemoveDepartment();
                break;
            case "5":
                ShowProfessorsOnDep();
                break;
        }
    }

    private void ShowProfessorsOnDep()
    {
        System.Console.WriteLine("Departments: ");
        string header = $"Id {"",5} | Name {"",2} | Professors";
        System.Console.WriteLine(header);
        foreach (Department department in _departmentDAO.GetAllDepartments())
        {
            System.Console.Write($"Id: {department.id,5} | Name: {department.departmentName,2}");
            foreach (Professor professor in department.professors)
            {
                System.Console.Write($" | {professor.id} | {professor.name}");
            }
            System.Console.WriteLine();
        }
    }

    private void ShowMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show All Departments");
        System.Console.WriteLine("2: Add Department");
        System.Console.WriteLine("3: Update Department");
        System.Console.WriteLine("4: Remove Department");
        System.Console.WriteLine("5: Show All Department Professors");
        System.Console.WriteLine("0: Back");
    }
}