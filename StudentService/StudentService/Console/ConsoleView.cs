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
        System.Console.WriteLine("5: Detailed professor");
        System.Console.WriteLine("0: Close");
    }

    private void ShowSubjectsMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show all subjects");
        System.Console.WriteLine("2: Add subject");
        System.Console.WriteLine("3: Update subject");
        System.Console.WriteLine("4: Remove subject");
        System.Console.WriteLine("5: Assign professor");
        System.Console.WriteLine("0: Close");
    }

    private void HandleStudentsMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                ShowAllStudents();
                break;
            case "2":
                AddStudent();
                break;
            case "3":
                UpdateStudent();
                break;
            case "4":
                RemoveStudent();
                break;
        }
    }

    private void HandleProfessorsMenuInput(string input)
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
                DetailedProfessor();
                break;
        }
    }

    private void HandleSubjectsMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                ShowAllSubjects();
                break;
            case "2":
                AddSubject();
                break;
            case "3":
                UpdateSubject();
                break;
            case "4":
                RemoveSubject();
                break;
            case "5":
                AssignProfessor();
                break;
        }
    }
    //****************************** Studenti ******************************
    private void ShowAllStudents()
    {
        PrintStudents(_studentDAO.GetAllStudents());
    }

    private void PrintStudents(List<Student> students)
    {
        System.Console.WriteLine("Students: ");
        string header = $"ID {"",6} | Surname {"",15} | Name {"",10} | IndexNumber {"",8} | Status {"",3} |";
        System.Console.WriteLine(header);
        foreach (Student s in students)
        {
            System.Console.WriteLine(s.id + " | " + s.surname + " | " + s.name + " | " + s.indexNumber + " | " + s.status + " |");
        }
    }
    private void AddStudent()
    {
        Student student = InputStudent();
        _studentDAO.AddStudent(student);
        System.Console.WriteLine("Student added");
    }

    private Student InputStudent()
    {
        System.Console.WriteLine("Enter student name: ");
        string name = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter student surname: ");
        string surname = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter student address: ");
        string address = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter student birthdate: ");
        DateTime birthdatezapravo = ConsoleViewUtils.SafeInputDate();
        System.Console.WriteLine("Enter student email: ");
        string email = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter student phone number: ");
        string phone = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter student index number: ");
        string index = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter student year of study: ");
        int year = ConsoleViewUtils.SafeInputYearOfStudy();
        System.Console.WriteLine("Enter student financing status (B/S): ");
        FinancingStatus status = ConsoleViewUtils.SafeInputFinance();
        float avg = 0;
        List<int> completed = [];
        List<Subject> uncompleted = [];

        return new Student(surname, name, address, birthdatezapravo, email, phone, index, year, status, avg, completed, uncompleted);
    }
    private void UpdateStudent()
    {
        System.Console.WriteLine("Enter student id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Student student = InputStudent();
        student.id = id;
        Student? updatedStudent = _studentDAO.UpdateStudent(student);
        if (updatedStudent == null)
        {
            System.Console.WriteLine("Student not found");
            return;
        }

        System.Console.WriteLine("Student updated");
    }
    private void RemoveStudent()
    {
        System.Console.WriteLine("Enter student id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Student? removedStudent = _studentDAO.RemoveStudent(id);
        if (removedStudent is null)
        {
            System.Console.WriteLine("Student not found");
            return;
        }

        System.Console.WriteLine("Student removed");
    }
    //****************************** Profesori ******************************
    private void ShowAllProfessors()
    {
        PrintProfessors(_professorDAO.GetAllProfessors());
    }
    private void AddProfessor()
    {
        Professor professor = InputProfessor();
        _professorDAO.AddProfessor(professor);
        System.Console.WriteLine("Professor added");
    }

    private Professor InputProfessor()
    {
        System.Console.WriteLine("Enter professor name: ");
        string name = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter professor surname: ");
        string surname = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter professor address: ");
        string address = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter professor birthdate: ");
        DateTime birthdatezapravo = ConsoleViewUtils.SafeInputDate();
        System.Console.WriteLine("Enter professor email: ");
        string email = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter professor phone number: ");
        string phone = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter professor id card number: ");
        int idc = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("Enter professor's years of experience: ");
        int godisk = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("Enter professor's degree: ");
        string deg = System.Console.ReadLine() ?? string.Empty;
        List<int> subs = [];

        return new Professor(surname, name, address, birthdatezapravo, email, phone, idc, deg, godisk, subs);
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
    private void DetailedProfessor() {
        List<Professor> professors = _professorDAO.GetAllProfessors();
        if (professors == null || professors.Count == 0)
        {
            System.Console.WriteLine("No professors exist in the system.");
            return;
        }

        System.Console.WriteLine("Enter professor ID: ");
        int newProfessorID = ConsoleViewUtils.SafeInputInt();

        //stack overflow
        bool professorExists = professors.Any(p => p.id == newProfessorID);
        if (!professorExists)
        {
            System.Console.WriteLine("No professors with the given ID exist.");
            return;
        }
        Professor professor = _professorDAO.GetProfessorById(newProfessorID);
        System.Console.WriteLine(professor.ToString());

        //Lijep ispis predmeta
        System.Console.WriteLine("SUBJECTS: ");
        StringBuilder sb = new StringBuilder();
        List<Subject> allsubjects = _subjectDAO.GetAllSubjects();
        var subjectsTaught = allsubjects.Where(subject => professor.subjects.Contains(subject.subjectID)).ToList();
        foreach (var s in subjectsTaught)
        {
            sb.Append($"  ID: {s.subjectID} Name: {s.name} ESPB: {s.numberOfESPB}");
            sb.Append(Environment.NewLine);
        }
        string predmeti = sb.ToString();
        System.Console.WriteLine(predmeti);
    }
    private void UpdateProfessor()
    {
        System.Console.WriteLine("Enter professor id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Professor professor = InputProfessor();
        professor.id = id;
        Professor? updatedProfessor = _professorDAO.UpdateProfessor(professor);
        if (updatedProfessor == null)
        {
            System.Console.WriteLine("Professor not found");
            return;
        }

        System.Console.WriteLine("Professor updated");
    }
    private void RemoveProfessor()
    {
        System.Console.WriteLine("Enter professor id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Professor? removedProfessor = _professorDAO.RemoveProfessor(id);
        if (removedProfessor is null)
        {
            System.Console.WriteLine("Professor not found");
            return;
        }

        System.Console.WriteLine("Professor removed");
    }
    //****************************** Predmeti ******************************
    private void ShowAllSubjects()
    {
        PrintSubjects(_subjectDAO.GetAllSubjects());
    }
    private void PrintSubjects(List<Subject> subjects)
    {
        // pitati profesora da li ispisujemo sve ili samo par parametara
        System.Console.WriteLine("Subjects: ");
        string header = $"ID {"",6} | Name {"",15} | NumberOfESPB {"",2} | ProfessorID |";
        System.Console.WriteLine(header);
        foreach (Subject s in subjects)
        {
            System.Console.WriteLine(s.subjectID + " | " + s.name + " | " + s.numberOfESPB + " | " + s.subjectProfessor + " |");
        }
    }
    private void AddSubject()
    {
        Subject subject = InputSubject();
        _subjectDAO.AddSubject(subject);
        System.Console.WriteLine("Subject added");
    }

    private Subject InputSubject()
    {
        System.Console.WriteLine("Enter subject name: ");
        string name = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter the semester the subject is in (SUMMER/WINTER): ");
        Semester semestar = ConsoleViewUtils.SafeInputSemester();
        System.Console.WriteLine("Enter subject's year: ");
        int godina = ConsoleViewUtils.SafeInputYearOfStudy();
        System.Console.WriteLine("Enter subject's number of ESPB: ");
        int bodovi = ConsoleViewUtils.SafeInputInt();
        
        List<Student> passed = [];
        List<Student> notpassed = [];

        return new Subject(name, semestar, godina, -1, bodovi, passed, notpassed);
    }
    private void UpdateSubject()
    {
        System.Console.WriteLine("Enter subject id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Subject subject = InputSubject();
        subject.subjectID = id;
        Subject? updatedSubject = _subjectDAO.UpdateSubject(subject);
        if (updatedSubject == null)
        {
            System.Console.WriteLine("Subject not found");
            return;
        }

        System.Console.WriteLine("Subject updated");
    }

    private void AssignProfessor() {
        System.Console.WriteLine("Enter subject ID: ");
        int subjectId = ConsoleViewUtils.SafeInputInt();

        Subject? subject = _subjectDAO.GetSubjectById(subjectId);
        if (subject == null)
        {
            System.Console.WriteLine("Subject not found");
            return;
        }

        List<Professor> professors = _professorDAO.GetAllProfessors();
        if (professors == null || professors.Count == 0)
        {
            System.Console.WriteLine("No professors exist in the system.");
            return;
        }

        System.Console.WriteLine("Enter new professor ID: ");
        int newProfessorID = ConsoleViewUtils.SafeInputInt();

        //stack overflow
        bool professorExists = professors.Any(p => p.id == newProfessorID);
        if (!professorExists)
        {
            System.Console.WriteLine("No professors with the given ID exist.");
            return;
        }

        subject.subjectProfessor = newProfessorID;

        Subject? updatedSubject = _subjectDAO.UpdateSubject(subject);
        if (updatedSubject == null)
        {
            System.Console.WriteLine("Failed to update subject");
            return;
        }

        Professor professor = _professorDAO.GetProfessorById(newProfessorID);
        professor.subjects.Add(subjectId);
        _professorDAO.UpdateProfessor(professor);

        System.Console.WriteLine("Subject professorID updated successfully");
    }
    private void RemoveSubject()
    {
        System.Console.WriteLine("Enter subject id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Subject? removedSubject = _subjectDAO.GetSubjectById(id);
        //Subject? removedSubject = _subjectDAO.RemoveSubject(id);
        if (removedSubject is null)
        {
            System.Console.WriteLine("Subject not found");
            return;
        }

        if (removedSubject.subjectProfessor == -1) 
        {
            removedSubject = _subjectDAO.RemoveSubject(id);
            System.Console.WriteLine("Subject removed");
            return;
        }

        Professor? professor = _professorDAO.GetProfessorById(removedSubject.subjectProfessor);
        removedSubject = _subjectDAO.RemoveSubject(id);
        System.Console.WriteLine("Subject removed");
        if (professor != null)
        {
            professor.subjects.Remove(id);
            _professorDAO.UpdateProfessor(professor);
            System.Console.WriteLine($"Subject ID {id} removed from Professor {professor.id}'s list.");
        }
        else
        {
            System.Console.WriteLine($"Professor with ID {id} not found.");
        }
    }
}