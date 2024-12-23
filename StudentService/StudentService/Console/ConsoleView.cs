using StudentService.Model.DAO;

namespace StudentService.Console;

public class ConsoleView
{
    private readonly StudentDAO _studentDAO;

    private readonly ProfessorDAO _professorDAO;
    private readonly SubjectDAO _subjectDAO;
    private readonly StudentSubjectDAO _studentSubjectDAO;

    private readonly DepartmentDAO _departmentDAO;
    private readonly ProfessorDepartmentDAO _professorDepartmentDAO;
    private readonly ProfessorSubjectDAO _professorSubjectDAO;

    private readonly GradeDAO _gradeDAO;
    public ConsoleView()
    {
        _studentDAO = new StudentDAO();
        _professorDAO = new ProfessorDAO();
        _subjectDAO = new SubjectDAO();
        _studentSubjectDAO = new StudentSubjectDAO(_studentDAO, _subjectDAO);
        _departmentDAO = new DepartmentDAO();
        _professorDepartmentDAO = new ProfessorDepartmentDAO(_professorDAO, _departmentDAO);
        _professorSubjectDAO = new ProfessorSubjectDAO(_professorDAO, _subjectDAO);
        _gradeDAO = new GradeDAO(_studentDAO, _subjectDAO);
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
                StudentConsoleView studView = new StudentConsoleView(_studentDAO, _studentSubjectDAO);
                studView.RunMenu(_subjectDAO);
                break;
            case "2":
                ProfessorConsoleView profView = new ProfessorConsoleView(_professorDAO);
                profView.RunMenu();
                break;
            case "3":
                SubjectConsoleView subjView = new SubjectConsoleView(_subjectDAO, _professorDAO);
                subjView.RunMenu();
                break;
            case "4":
                DepartmentConsoleView depView = new DepartmentConsoleView(_departmentDAO);
                depView.RunMenu(_professorDAO);
                break;
            case "5":
                GradeConsoleView examGrView = new GradeConsoleView(_gradeDAO, _studentDAO, _subjectDAO);
                examGrView.RunMenu();
                break;
        }
    }
    private void ShowMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Students");
        System.Console.WriteLine("2: Professors");
        System.Console.WriteLine("3: Subjects");
        System.Console.WriteLine("4: Departments");
        System.Console.WriteLine("5: Grades");
        System.Console.WriteLine("0: Close");
    }
}