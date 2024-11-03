using StudentService.DAO;
using StudentService.Model;
using System.Text;

namespace StudentService.Console;

class ConsoleView
{
    private readonly StudentDAO _studentDAO;
    private readonly ProfessorDAO _professorDAO;
    private readonly SubjectDAO _subjectDAO;


    public ConsoleView(StudentDAO studentDAO, ProfessorDAO professorDAO, SubjectDAO subjectDAO)
    {
        this._studentDAO = studentDAO;
        this._professorDAO = professorDAO;  
        this._subjectDAO = subjectDAO;
    }

    public void RunMenu()
    {
        while (true)
        {
            ShowMenu();
            string userInput = System.Console.ReadLine() ?? "0";
            if (userInput == "0") break;
            HandleMenuInput(userInput);
            string userInputSubMenu = System.Console.ReadLine() ?? "0";
            if (userInputSubMenu == "0") break;
            switch (userInput)
            {
                case "1":
                    HandleStudentsMenuInput(userInputSubMenu);
                    break;
                case "2":
                    HandleProfessorsMenuInput(userInputSubMenu);
                    break;
                case "3":
                    HandleSubjectsMenuInput(userInputSubMenu);
                    break;
            }
        }
    }

    private void ShowMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Students");
        System.Console.WriteLine("2: Professors");
        System.Console.WriteLine("3: Subjects");
        System.Console.WriteLine("0: Close");
    }

    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                ShowStudentsMenu();
                break;
            case "2":
                ShowProfessorsMenu();
                break;
            case "3":
                ShowSubjectsMenu();
                break;
        }
    }

    private void ShowStudentsMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show all students");
        System.Console.WriteLine("2: Add student");
        System.Console.WriteLine("3: Update student");
        System.Console.WriteLine("4: Remove student");
        System.Console.WriteLine("0: Close");
    }

    private void ShowProfessorsMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show all professors");
        System.Console.WriteLine("2: Add professor");
        System.Console.WriteLine("3: Update professor");
        System.Console.WriteLine("4: Remove professor");
        System.Console.WriteLine("0: Close");
    }

    private void ShowSubjectsMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show all subjects");
        System.Console.WriteLine("2: Add subject");
        System.Console.WriteLine("3: Update subject");
        System.Console.WriteLine("4: Remove subject");
        System.Console.WriteLine("0: Close");
    }

    private void HandleStudentsMenuInput(string input)
    {
        //switch (input)
        //{
        //    case "1":
        //        ShowAllStudents();
        //        break;
        //    case "2":
        //        AddStudent();
        //        break;
        //    case "3":
        //        UpdateStudent();
        //        break;
        //    case "4":
        //        RemoveStudent();
        //        break;
        //}
    }

    private void HandleProfessorsMenuInput(string input)
    {
        //switch (input)
        //{
        //    case "1":
        //        ShowAllProfessors();
        //        break;
        //    case "2":
        //        AddProfessor();
        //        break;
        //    case "3":
        //        UpdateProfessor();
        //        break;
        //    case "4":
        //        RemoveProfessor();
        //        break;
        //}
    }

    private void HandleSubjectsMenuInput(string input)
    {
        //switch (input)
        //{
        //    case "1":
        //        ShowAllSubjects();
        //        break;
        //    case "2":
        //        AddSubject();
        //        break;
        //    case "3":
        //        UpdateSubject();
        //        break;
        //    case "4":
        //        RemoveSubject();
        //        break;
        //}
    }

    private void PrintStudents(List<Student> students)
    {
        // pitati profesora da li ispisujemo sve ili samo par parametara
        System.Console.WriteLine("Students: ");
        string header = $"ID {"",6} | Surname {"",15} | Name {"",10} | IndexNumber {"",8} |";
        System.Console.WriteLine(header);
        foreach (Student s in students)
        {
            System.Console.WriteLine(s.id + " | " + s.surname + " | " + s.name + " | " + s.indexNumber + " |");
        }
    }

    private void PrintProfessors(List<Professor> professors)
    {
        // pitati profesora da li ispisujemo sve ili samo par parametara
        System.Console.WriteLine("Professors: ");
        string header = $"ID {"",6} | Surname {"",15} | Name {"",10} | IDCardNumber {"",8} |";
        System.Console.WriteLine(header);
        foreach (Professor p in professors)
        {
            System.Console.WriteLine(p.id + " | " + p.surname + " | " + p.name + " | " + p.idCardNumber + " |");
        }
    }

    private void PrintSubjects(List<Subject> subjects)
    {
        // pitati profesora da li ispisujemo sve ili samo par parametara
        System.Console.WriteLine("Subjects: ");
        string header = $"ID {"",6} | Name {"",15} | NumberOfESPB {"",2} |";
        System.Console.WriteLine(header);
        foreach (Subject s in subjects)
        {
            System.Console.WriteLine(s.subjectID + " | " + s.name + " | " + s.numberOfESPB + " |");
        }
    }

}