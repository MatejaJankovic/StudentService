using StudentService.Model.DAO;
using StudentService.Model;

namespace StudentService.Console;

public class ProfessorConsoleView
{
    private readonly ProfessorDAO _professorsDAO;

    public ProfessorConsoleView(ProfessorDAO professorsDAO)
    {
        _professorsDAO = professorsDAO;
    }

    private Professor InputProfessor()
    {
        System.Console.WriteLine("PROFESSOR\nEnter surname: ");
        string surname = ConsoleViewUtils.SafeInputString("surname");
        
        System.Console.WriteLine("Enter name: ");
        string name = ConsoleViewUtils.SafeInputString("name");
        
        System.Console.WriteLine("Enter birth date (e.g. mm/dd/yy): ");
        DateOnly date = ConsoleViewUtils.SafeInputDate();
        
        System.Console.WriteLine("Enter address street: ");
        string street = ConsoleViewUtils.SafeInputString("street");
        
        System.Console.WriteLine("Enter address number: ");
        int number = ConsoleViewUtils.SafeInputInt();
        
        System.Console.WriteLine("Enter address place: ");
        string place = ConsoleViewUtils.SafeInputString("place");
        
        System.Console.WriteLine("Enter address country: ");
        string country = ConsoleViewUtils.SafeInputString("country");
        
        System.Console.WriteLine("Enter phone number: ");
        string phoneNumber = ConsoleViewUtils.SafeInputString("phone number");
        
        System.Console.WriteLine("Enter e-mail address: ");
        string email = ConsoleViewUtils.SafeInputString("e-mail address");
        
        System.Console.WriteLine("Enter ID number: ");
        int id = ConsoleViewUtils.SafeInputInt();
        
        System.Console.WriteLine("Enter degree: ");
        string degree = ConsoleViewUtils.SafeInputString("degree");
        
        System.Console.WriteLine("Enter years of experience: ");
        int years = ConsoleViewUtils.SafeInputInt();

        return new Professor(surname, name, date, street, number, place, country, phoneNumber, email, id, degree, years);
    }

    private void AddProfessor()
    {
        Professor professor = InputProfessor();
        _professorsDAO.AddProfessor(professor);
        System.Console.WriteLine("Professor added");
    }
    
    private int InputId()
    {
        System.Console.WriteLine("Enter professor ID: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void UpdateProfessor()
    {
        int idNumber = InputId();
        Professor professor = InputProfessor();
        professor.idCardNumber = idNumber;
        Professor? updatedProfessor = _professorsDAO.UpdateProfessor(professor);
        if (updatedProfessor == null)
        {
            System.Console.WriteLine("Professor not found");
            return;
        }
        
        System.Console.WriteLine("Professor updated");
    }

    private void RemoveProfessor()
    {
        int id = InputId();
        Professor? removedProfessor = _professorsDAO.RemoveProfessor(id);
        if (removedProfessor != null && removedProfessor.id == -1)
            return;
        if (removedProfessor is null)
        {
            System.Console.WriteLine("Professor not found");
            return;
        }
        
        System.Console.WriteLine("Professor removed");
    }

    private void ShowAllProfessors()
    {
        PrintProfessors(_professorsDAO.GetAllProfessors());
    }

    private void PrintProfessors(List<Professor> professors)
    {
        System.Console.WriteLine("Professors: ");
        string header = $"LastName {"", 7} | Name {"", 8} | DateOfBirth {"", 20} | PhoneNumber {"", 10} | Email {"", 10} | IdNumber {"", 5} | Title {"", 8} | YearsOfService {"", 4}";
        System.Console.WriteLine(header);
        foreach (Professor p in professors)
            System.Console.WriteLine(p);
    }
    public void RunMenu()
    {
        while (true)
        {
            ShowMenu();
            string userInput = System.Console.ReadLine() ?? "0";
            if (userInput == "0") break;
            HandleMenuInput(userInput);
        }
    }
    
    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                ShowAllProfessors();
                break;
            case "2":
                AddProfessor();
                break;
            case "3":
                UpdateProfessor();
                break;
            case "4": 
                RemoveProfessor(); 
                break;
            case "5":
                ShowProfessorSubjects();
                break;
        }
    }

    private void ShowProfessorSubjects()
    {
        System.Console.WriteLine("Professors: ");
        string header = $"Id {"",5} | LastName {"",8} | Name {"",8} | Subjects";
        System.Console.WriteLine(header);
        foreach (Professor professor in _professorsDAO.GetAllProfessors())
        {
            System.Console.Write($"Id: {professor.id,5} | LastName: {professor.surname,8} | Name: {professor.name,8}");
            foreach (Subject subject in professor.subjects)
            {
                System.Console.Write($" | {subject.id} | {subject.name}");
            }
            System.Console.WriteLine();
        }
    }

    
    private void ShowMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show All Professors");
        System.Console.WriteLine("2: Add Professor");
        System.Console.WriteLine("3: Update Professor");
        System.Console.WriteLine("4: Remove Professor");
        System.Console.WriteLine("5: Show professor subjects");
        System.Console.WriteLine("0: Back");
    }
}