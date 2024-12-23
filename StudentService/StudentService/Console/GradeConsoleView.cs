using StudentService.Model.DAO;
using StudentService.Model;
using Microsoft.VisualBasic.CompilerServices;

namespace StudentService.Console;

public class GradeConsoleView
{
    private readonly GradeDAO _gradeDAO;

    private readonly StudentDAO _studentDAO;
    private readonly SubjectDAO _subjectDAO;

    public GradeConsoleView(GradeDAO gradeDAO, StudentDAO studentDAO, SubjectDAO subjectDAO)
    {
        _gradeDAO = gradeDAO;
        _studentDAO = studentDAO;
        _subjectDAO = subjectDAO;
    }

    private Grade? InputGrade()
    {
        List<int> studentIds = new List<int>();
        foreach (Student student in _studentDAO.GetAllStudents())
        {
            if (student.uncompletedSubjects.Count > 0)
                studentIds.Add(student.id);
        }
        if (studentIds.Count == 0)
        {
            System.Console.WriteLine("No student has uncompleted subjects.");
            return null;
        }

        System.Console.Write("GRADE\nEnter student ID (");
        for (int i = 0; i < studentIds.Count-1; i++)
            System.Console.Write($"{studentIds[i]}, ");
        System.Console.WriteLine($"{studentIds[^1]}): ");
        
        int studId = ConsoleViewUtils.SafeInputInt();
        while (!studentIds.Contains(studId))
        {
            System.Console.WriteLine("Wrong student ID. Try again: ");
            studId = ConsoleViewUtils.SafeInputInt();
        }

        List<int> correctIds = new List<int>();
        System.Console.Write("Enter subjectId (");
        foreach (Subject subject in _subjectDAO.GetAllSubjects())
        {
            if (subject.studentsNotPassed.Exists(s => s.id == studId))
                correctIds.Add(subject.id);
        }

        for (int i = 0; i < correctIds.Count - 1; i++)
            System.Console.Write($"{correctIds[i]}, ");
        System.Console.WriteLine($"{correctIds[^1]}): ");
        
        int subjectId = ConsoleViewUtils.SafeInputInt();
        while (!correctIds.Contains(subjectId))
        {
            System.Console.WriteLine("Wrong subject ID. Try again: ");
            subjectId = ConsoleViewUtils.SafeInputInt();
        }
        
        System.Console.WriteLine("Enter grade: ");
        int grade = ConsoleViewUtils.SafeInputInt();
        while (grade < 6 || grade > 10)
        {
            System.Console.WriteLine("Not a valid grade. Enter a number from 6-10: ");
            grade = ConsoleViewUtils.SafeInputInt();
        }

        System.Console.WriteLine("Enter date (e.g. mm/dd/yy): ");
        DateOnly date = ConsoleViewUtils.SafeInputDate();

        return new Grade(studId, subjectId, grade, date);
    }

    private void AddGrade()
    {
        Grade? grade = InputGrade();
        if (grade == null)
        {
            System.Console.WriteLine("Failed to add grade");
            return;
        }
        _gradeDAO.AddGrade(grade);
        System.Console.WriteLine("Grade added");
    }
    
    private void UpdateGrade()
    {
        Grade grade = InputGrade();
        Grade? updatedGrade = _gradeDAO.UpdateGrade(grade);
        if (updatedGrade == null)
        {
            System.Console.WriteLine("Grade not found");
            return;
        }
        
        System.Console.WriteLine("Grade updated");
    }
    private int InputStudId()
    {
        System.Console.WriteLine("Enter student ID: ");
        return ConsoleViewUtils.SafeInputInt();
    }

    private int InputSubjId()
    {
        System.Console.WriteLine("Enter subject ID: ");
        return ConsoleViewUtils.SafeInputInt();
    }

    private void RemoveGrade()
    {
        int studId = InputStudId();
        int subjId = InputSubjId();
        Grade? removeGrade = _gradeDAO.RemoveGrade(studId, subjId);
        if (removeGrade is null)
        {
            System.Console.WriteLine("Grade not found");
            return;
        }
        
        System.Console.WriteLine("Grade removed");
        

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

    private void ShowAllGrades()
    {
        PrintGrades(_gradeDAO.GetAllGrades());
    }

    private void PrintGrades(List<Grade> grades)
    {
        System.Console.WriteLine("Grades: ");
        string header = $"StudentId {"",3} | SubjectId {"",3} | Grade {"",3} | Date {"",3}";
        System.Console.WriteLine(header);
        foreach (Grade e in grades)
            System.Console.WriteLine(e);
    }
    private void HandleMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                ShowAllGrades();
                break;
            case "2":
                AddGrade();
                break;
            case "3":
                UpdateGrade();
                break;
            case "4":
                RemoveGrade();
                break;
        }
    }
    
    private void ShowMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show All Grades");
        System.Console.WriteLine("2: Add Grade");
        System.Console.WriteLine("3: Update Grade");
        System.Console.WriteLine("4: Remove Grade");
        System.Console.WriteLine("0: Back");
    }
}