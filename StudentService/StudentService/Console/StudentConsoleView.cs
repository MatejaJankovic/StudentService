using StudentService.Model;
using StudentService.Model.DAO;

namespace StudentService.Console;

public class StudentConsoleView
{
    private readonly StudentDAO _studentDAO;
    private readonly StudentSubjectDAO _studentSubjectDAO;
    public StudentConsoleView(StudentDAO studentDAO, StudentSubjectDAO studentSubjectDAO)
    {
        _studentDAO = studentDAO;
        _studentSubjectDAO = studentSubjectDAO;
    }

    private Student InputStudent(SubjectDAO subjectDAO)
    {
        System.Console.WriteLine("STUDENT\nEnter surname: ");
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
        string phone = ConsoleViewUtils.SafeInputString("phone number");

        System.Console.WriteLine("Enter e-mail address: ");
        string email = ConsoleViewUtils.SafeInputString("e-mail address");

        System.Console.WriteLine("Enter study programme designation: ");
        string programme = ConsoleViewUtils.SafeInputString("study programme designation");

        System.Console.WriteLine("Enter enrollment number: ");
        int enrollNum = ConsoleViewUtils.SafeInputInt();

        System.Console.WriteLine("Enter enrollment year: ");
        int enrollYear = ConsoleViewUtils.SafeInputInt();

        System.Console.WriteLine("Enter current year of study: ");
        int year = ConsoleViewUtils.SafeInputInt();

        System.Console.WriteLine("Enter status(B or S): ");
        FinancingStatus status = ConsoleViewUtils.SafeInputFinance();

        return new Student(surname, name, date, street, number, place, country, phone,
            email, programme, enrollNum, enrollYear, year, status);
    }
    
    private void AddStudent(SubjectDAO subjectDAO)
    {
        if (subjectDAO.GetAllSubjects().Count == 0)
        {
            System.Console.WriteLine("Student cannot be added! There are no subjects.");
            return;
        }
        Student student = InputStudent(subjectDAO);
        Subject subject = subjectDAO.GetSubjectAddStudent(student);
        student.uncompletedSubjects.Add(subject);
        _studentDAO.AddStudent(student);
        StudentSubject studentSubject = new StudentSubject(student.id, subject.id);
        _studentSubjectDAO.AddStudentSubject(studentSubject);
        System.Console.WriteLine("Student added");
    }

    private int InputId()
    {
        System.Console.WriteLine("Enter student ID: ");
        return ConsoleViewUtils.SafeInputInt();
    }
    private void UpdateStudent(SubjectDAO subjectDAO)
    {
        int id = InputId();
        Student student = InputStudent(subjectDAO)!;
        student.id = id;
        Student? updateStudent = _studentDAO.UpdateStudent(student);
        if (updateStudent == null)
        {
            System.Console.WriteLine("Student not found");
            return;
        }
        
        System.Console.WriteLine("Student updated");
    }

    private void RemoveStudent()
    {
        int id = InputId();
        Student? removedStudent = _studentDAO.RemoveStudent(id);
        if (removedStudent != null && removedStudent.id == -1)
            return;
        if (removedStudent == null)
        {
            System.Console.WriteLine("Student not found");
            return;
        }
        
        System.Console.WriteLine("Student removed");
    }

    private void RemoveSubjectForStudent(SubjectDAO subjectDAO, StudentSubjectDAO studentSubjectDAO)
    {
        int studentId = InputId();
        Student? student = _studentDAO.GetStudentById(studentId);
        if (student == null)
        {
            System.Console.WriteLine("Student does not exists.");
            return;
        }
        System.Console.WriteLine("Enter subject ID you want to remove: ");
        int subjectId = ConsoleViewUtils.SafeInputInt();
        Subject? removedStudentSubject = _studentDAO.RemoveSubjectForStudent(studentId, subjectId, studentSubjectDAO);
        if (removedStudentSubject == null)
            System.Console.WriteLine("Could not find requested subject");
        else
        {
            subjectDAO.RemoveStudentDidNotPass(student, subjectId);
            System.Console.WriteLine("Student's subject removed.");
        }
    }
    
    public void RunMenu(SubjectDAO subjectDAO)
    {
        while (true)
        {
            ShowMenu();
            string userInput = System.Console.ReadLine() ?? "0";
            if (userInput == "0") break;
            HandleMenuInput(userInput, subjectDAO);
        }
    }
    
    private void HandleMenuInput(string input, SubjectDAO subjectDAO)
    {
        switch (input)
        {
            case "1":
                ShowAllStudents();
                break;
            case "2":
                AddStudent(subjectDAO);
                break;
            case "3": 
                UpdateStudent(subjectDAO);
                break;
            case "4":
                RemoveStudent();
                break;
            case "5":
                ShowStudentUnsubmittedSubjects();
                break;
            case "6":
                ShowStudentGrades();
                break;
            case "7":
                RemoveSubjectForStudent(subjectDAO, _studentSubjectDAO);
                break;
        }
    }
    private void PrintStudents(List<Student> students)
    {
        System.Console.WriteLine("Students: ");
        string header = $"Id {"", 5} | LastName {"", 8} | Name {"", 8} | DateOfBirth {"", 15} | Street {"", 10} | Number {"", 2} | City {"", 6} | Country {"", 6} | StudyProgrammeMark {"", 3} | EnrollmentNumber {"", 2} | EnrollmentYear {"", 4} | PhoneNumber {"", 12} | Email {"", 12} | CurrentYearOfStudy {"", 1} | Status {"", 1} | AverageGrade {"", 4}";
        System.Console.WriteLine(header);
        foreach (Student s in students)
        {
            System.Console.WriteLine(s);
        }
    }
    private void ShowAllStudents()
    {
        PrintStudents(_studentDAO.GetAllStudents());
    }

    private void ShowStudentUnsubmittedSubjects()
    {
        System.Console.WriteLine("Students: ");
        string header = $"Id {"",5} | LastName {"",8} | Name {"",8} | Subjects";
        System.Console.WriteLine(header);
        foreach (Student student in _studentDAO.GetAllStudents())
        {
            System.Console.Write($"Id: {student.id,5} | LastName: {student.surname, 8} | Name: {student.name,8}");
            foreach (Subject subject in student.uncompletedSubjects)
            {
                System.Console.Write($" | {subject.id} | {subject.name}");
            }
            System.Console.WriteLine();
        }
    }

    private void ShowStudentGrades()
    {
        System.Console.WriteLine("Students: ");
        string header = $"Id {"",5} | LastName {"",8} | Name {"",8} | Grades";
        System.Console.WriteLine(header);
        foreach (Student student in _studentDAO.GetAllStudents())
        {
            System.Console.Write($"Id: {student.id,5} | LastName: {student.surname,8} | Name: {student.name,8}");
            foreach (Grade grade in student.grades)
            {
                System.Console.Write($" | SubjectId: {grade.subjectID} | SubjectName: {grade.subject.name} | Grade: {grade.grade}");
            }
            System.Console.WriteLine();
        }
    }
    
    private void ShowMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show All Students");
        System.Console.WriteLine("2: Add Student");
        System.Console.WriteLine("3: Update Student");
        System.Console.WriteLine("4: Remove Student");
        System.Console.WriteLine("5: Show Students' Unsubmitted Subjects");
        System.Console.WriteLine("6: Show Students' Grades");
        System.Console.WriteLine("7: Remove Student's subject");
        System.Console.WriteLine("0: Back");
    }
}