using StudentService.Model;
using StudentService.Model.DAO;
using System.Text;

namespace StudentService.Controller;

class ConsoleView
{
    private readonly StudentDAO _studentDAO;
    private readonly ProfessorDAO _professorDAO;
    private readonly SubjectDAO _subjectDAO;
    private readonly DepartmentDAO _departmentDAO;
    private readonly IndexDAO _indexDAO;
    private readonly AddressDAO _addressDAO;
    private readonly GradeDAO _gradeDAO;

    public ConsoleView(StudentDAO studentDAO,
                        ProfessorDAO professorDAO,
                        SubjectDAO subjectDAO,
                        DepartmentDAO departmentDAO,
                        IndexDAO indexDAO,
                        AddressDAO addressDAO,
                        GradeDAO gradeDAO)
    {
        _studentDAO = studentDAO;
        _professorDAO = professorDAO;
        _subjectDAO = subjectDAO;
        _departmentDAO = departmentDAO;
        _indexDAO = indexDAO;
        _addressDAO = addressDAO;
        _gradeDAO = gradeDAO;
    }

    public void RunMenu()
    {
        while (true)
        {
            ShowMenu();
            string userInput = Console.ReadLine() ?? "0";
            if (userInput == "0") break;
            HandleMenuInput(userInput);
            string userInputSubMenu = Console.ReadLine() ?? "0";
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
                case "4":
                    HandleDepartmentsMenuInput(userInputSubMenu);
                    break;
                case "5":
                    HandleAddressesMenuInput(userInputSubMenu);
                    break;
                case "6":
                    HandleIndexesMenuInput(userInputSubMenu);
                    break;
                case "7":
                    HandleGradesMenuInput(userInputSubMenu);
                    break;
            }
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine("\nChoose an option: ");
        Console.WriteLine("1: Students");
        Console.WriteLine("2: Professors");
        Console.WriteLine("3: Subjects");
        Console.WriteLine("4: Departments");
        Console.WriteLine("5: Addresses");
        Console.WriteLine("6: Indexes");
        Console.WriteLine("7: Grades");
        Console.WriteLine("0: Close");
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
            case "4":
                ShowDepartmentsMenu();
                break;
            case "5":
                ShowAddressesMenu();
                break;
            case "6":
                ShowIndexesMenu();
                break;
            case "7":
                ShowGradesMenu();
                break;
        }
    }

    private void ShowStudentsMenu()
    {
        Console.WriteLine("\nChoose an option: ");
        Console.WriteLine("1: Show all students");
        Console.WriteLine("2: Add student");
        Console.WriteLine("3: Update student");
        Console.WriteLine("4: Remove student");
        Console.WriteLine("0: Close");
    }

    private void ShowProfessorsMenu()
    {
        Console.WriteLine("\nChoose an option: ");
        Console.WriteLine("1: Show all professors");
        Console.WriteLine("2: Add professor");
        Console.WriteLine("3: Update professor");
        Console.WriteLine("4: Remove professor");
        Console.WriteLine("5: Detailed professor");
        Console.WriteLine("0: Close");
    }

    private void ShowSubjectsMenu()
    {
        Console.WriteLine("\nChoose an option: ");
        Console.WriteLine("1: Show all subjects");
        Console.WriteLine("2: Add subject");
        Console.WriteLine("3: Update subject");
        Console.WriteLine("4: Remove subject");
        Console.WriteLine("5: Assign professor");
        Console.WriteLine("0: Close");
    }
    private void ShowDepartmentsMenu()
    {
        Console.WriteLine("\nChoose an option: ");
        Console.WriteLine("1: Show all departments");
        Console.WriteLine("2: Add department");
        Console.WriteLine("3: Update department");
        Console.WriteLine("4: Remove department");
        Console.WriteLine("0: Close");
    }
    private void ShowAddressesMenu()
    {
        Console.WriteLine("\nChoose an option: ");
        Console.WriteLine("1: Show all addresses");
        Console.WriteLine("2: Add address");
        Console.WriteLine("3: Update address");
        Console.WriteLine("4: Remove address");
        Console.WriteLine("0: Close");
    }
    private void ShowIndexesMenu()
    {
        Console.WriteLine("\nChoose an option: ");
        Console.WriteLine("1: Show all indexes");
        Console.WriteLine("2: Add index");
        Console.WriteLine("3: Update index");
        Console.WriteLine("4: Remove index");
        Console.WriteLine("0: Close");
    }
    private void ShowGradesMenu()
    {
        Console.WriteLine("\nChoose an option: ");
        Console.WriteLine("1: Show all grades");
        Console.WriteLine("2: Add grade");
        Console.WriteLine("3: Update grade");
        Console.WriteLine("4: Remove grade");
        Console.WriteLine("0: Close");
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
    private void HandleDepartmentsMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                ShowAllDepartments();
                break;
            case "2":
                AddDepartment();
                break;
            case "3":
                UpdateDepartment();
                break;
            case "4":
                RemoveDepartment();
                break;
        }
    }
    private void HandleAddressesMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                ShowAllAddresses();
                break;
            case "2":
                AddAddress();
                break;
            case "3":
                UpdateAddress();
                break;
            case "4":
                RemoveAddress();
                break;
        }
    }
    private void HandleIndexesMenuInput(string input)
    {
        switch (input)
        {
            case "1":
                ShowAllIndexes();
                break;
            case "2":
                AddIndex();
                break;
            case "3":
                UpdateIndex();
                break;
            case "4":
                RemoveIndex();
                break;
        }
    }
    private void HandleGradesMenuInput(string input)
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
    //****************************** Studenti ******************************
    private void ShowAllStudents()
    {
        PrintStudents(_studentDAO.GetAllStudents());
    }

    private void PrintStudents(List<Student> students)
    {
        Console.WriteLine("Students: ");
        string header = $"ID {"",6} | Surname {"",15} | Name {"",10} | IndexNumber {"",8} | Status {"",3} |";
        Console.WriteLine(header);
        foreach (Student s in students)
        {
            Console.WriteLine(s.id + " | " + s.surname + " | " + s.name + " | " + s.indexNumber + " | " + s.status + " |");
        }
    }
    private void AddStudent()
    {
        Student student = InputStudent();
        _studentDAO.AddStudent(student);
        Console.WriteLine("Student added");
    }

    private Student InputStudent()
    {
        Console.WriteLine("Enter student name: ");
        string name = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter student surname: ");
        string surname = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter student address: ");
        string address = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter student birthdate: ");
        DateOnly birthdatezapravo = ConsoleViewUtils.SafeInputDate();
        Console.WriteLine("Enter student email: ");
        string email = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter student phone number: ");
        string phone = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter student index number: ");
        string index = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter student year of study: ");
        int year = ConsoleViewUtils.SafeInputYearOfStudy();
        Console.WriteLine("Enter student financing status (B/S): ");
        FinancingStatus status = ConsoleViewUtils.SafeInputFinance();
        float avg = 0;
        List<int> completed = [];
        List<Subject> uncompleted = [];

        return new Student(surname, name, address, birthdatezapravo, email, phone, index, year, status, avg, completed, uncompleted);
    }
    private void UpdateStudent()
    {
        Console.WriteLine("Enter student id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Student student = InputStudent();
        student.id = id;
        Student? updatedStudent = _studentDAO.UpdateStudent(student);
        if (updatedStudent == null)
        {
            Console.WriteLine("Student not found");
            return;
        }

        Console.WriteLine("Student updated");
    }
    private void RemoveStudent()
    {
        Console.WriteLine("Enter student id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Student? removedStudent = _studentDAO.RemoveStudent(id);
        if (removedStudent is null)
        {
            Console.WriteLine("Student not found");
            return;
        }

        Console.WriteLine("Student removed");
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
        Console.WriteLine("Professor added");
    }

    private Professor InputProfessor()
    {
        Console.WriteLine("Enter professor name: ");
        string name = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter professor surname: ");
        string surname = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter professor address: ");
        string address = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter professor birthdate: ");
        DateOnly birthdatezapravo = ConsoleViewUtils.SafeInputDate();
        Console.WriteLine("Enter professor email: ");
        string email = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter professor phone number: ");
        string phone = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter professor id card number: ");
        int idc = ConsoleViewUtils.SafeInputInt();
        Console.WriteLine("Enter professor's years of experience: ");
        int godisk = ConsoleViewUtils.SafeInputInt();
        Console.WriteLine("Enter professor's degree: ");
        string deg = Console.ReadLine() ?? string.Empty;
        List<int> subs = [];

        return new Professor(surname, name, address, birthdatezapravo, email, phone, idc, deg, godisk, subs);
    }
    private void PrintProfessors(List<Professor> professors)
    {
        Console.WriteLine("Professors: ");
        string header = $"ID {"",6} | Surname {"",15} | Name {"",10} | IDCardNumber {"",8} |";
        Console.WriteLine(header);
        foreach (Professor p in professors)
        {
            Console.WriteLine(p.id + " | " + p.surname + " | " + p.name + " | " + p.idCardNumber + " |");
        }
    }
    private void DetailedProfessor()
    {
        List<Professor> professors = _professorDAO.GetAllProfessors();
        if (professors == null || professors.Count == 0)
        {
            Console.WriteLine("No professors exist in the system.");
            return;
        }

        Console.WriteLine("Enter professor ID: ");
        int newProfessorID = ConsoleViewUtils.SafeInputInt();

        //stack overflow
        bool professorExists = professors.Any(p => p.id == newProfessorID);
        if (!professorExists)
        {
            Console.WriteLine("No professors with the given ID exist.");
            return;
        }
        Professor professor = _professorDAO.GetProfessorById(newProfessorID);
        Console.WriteLine(professor.ToString());

        //Lijep ispis predmeta
        Console.WriteLine("SUBJECTS: ");
        StringBuilder sb = new StringBuilder();
        List<Subject> allsubjects = _subjectDAO.GetAllSubjects();
        var subjectsTaught = allsubjects.Where(subject => professor.subjects.Contains(subject.subjectID)).ToList();
        foreach (var s in subjectsTaught)
        {
            sb.Append($"  ID: {s.subjectID} Name: {s.name} ESPB: {s.numberOfESPB}");
            sb.Append(Environment.NewLine);
        }
        string predmeti = sb.ToString();
        Console.WriteLine(predmeti);
    }
    private void UpdateProfessor()
    {
        Console.WriteLine("Enter professor id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Professor professor = InputProfessor();
        professor.id = id;
        Professor? updatedProfessor = _professorDAO.UpdateProfessor(professor);
        if (updatedProfessor == null)
        {
            Console.WriteLine("Professor not found");
            return;
        }

        Console.WriteLine("Professor updated");
    }
    private void RemoveProfessor()
    {
        Console.WriteLine("Enter professor id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Professor? removedProfessor = _professorDAO.RemoveProfessor(id);
        if (removedProfessor is null)
        {
            Console.WriteLine("Professor not found");
            return;
        }
        //Postaviti ID profesora predmeta na -1
        Console.WriteLine("Professor removed");
    }
    //****************************** Predmeti ******************************
    private void ShowAllSubjects()
    {
        PrintSubjects(_subjectDAO.GetAllSubjects());
    }
    private void PrintSubjects(List<Subject> subjects)
    {
        // pitati profesora da li ispisujemo sve ili samo par parametara
        Console.WriteLine("Subjects: ");
        string header = $"ID {"",6} | Name {"",15} | NumberOfESPB {"",2} | ProfessorID |";
        Console.WriteLine(header);
        foreach (Subject s in subjects)
        {
            Console.WriteLine(s.subjectID + " | " + s.name + " | " + s.numberOfESPB + " | " + s.subjectProfessor + " |");
        }
    }
    private void AddSubject()
    {
        Subject subject = InputSubject();
        _subjectDAO.AddSubject(subject);
        Console.WriteLine("Subject added");
    }

    private Subject InputSubject()
    {
        Console.WriteLine("Enter subject name: ");
        string name = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter the semester the subject is in (SUMMER/WINTER): ");
        Semester semestar = ConsoleViewUtils.SafeInputSemester();
        Console.WriteLine("Enter subject's year: ");
        int godina = ConsoleViewUtils.SafeInputYearOfStudy();
        Console.WriteLine("Enter subject's number of ESPB: ");
        int bodovi = ConsoleViewUtils.SafeInputInt();

        List<Student> passed = [];
        List<Student> notpassed = [];

        return new Subject(name, semestar, godina, -1, bodovi, passed, notpassed);
    }
    private void UpdateSubject()
    {
        Console.WriteLine("Enter subject id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Subject subject = InputSubject();
        subject.subjectID = id;
        Subject? updatedSubject = _subjectDAO.UpdateSubject(subject);
        if (updatedSubject == null)
        {
            Console.WriteLine("Subject not found");
            return;
        }

        Console.WriteLine("Subject updated");
    }
    private void AssignProfessor()
    {
        Console.WriteLine("Enter subject ID: ");
        int subjectId = ConsoleViewUtils.SafeInputInt();
        Console.WriteLine("Enter professor ID: ");
        int professorId = ConsoleViewUtils.SafeInputInt();

        if (_subjectDAO.AssignProfessor(subjectId, professorId))
            Console.WriteLine("Subject assignment complete.");
        else
            Console.WriteLine("Unsuccessful assignment.");
    }
    private void RemoveSubject()
    {
        Console.WriteLine("Enter subject id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Subject? removedSubject = _subjectDAO.RemoveSubject(id);
        if (removedSubject is null)
        {
            Console.WriteLine("Subject not removed.");
            return;
        }

        Console.WriteLine("Subject removed.");
    }

    //****************************** Katedre ******************************
    private void ShowAllDepartments()
    {
        PrintDepartments(_departmentDAO.GetAllDepartments());
    }
    private void PrintDepartments(List<Department> departments)
    {
        Console.WriteLine("Departments: ");
        string header = $"ID {"",6} | Name {"",15} | HeadOfDept {"",2} |";
        Console.WriteLine(header);
        foreach (Department s in departments)
        {
            Console.WriteLine(s.departmentID + " | " + s.departmentName + " | " + s.headOfTheDepartment + " |");
        }
    }
    private void AddDepartment()
    {
        Department department = InputDepartment();
        _departmentDAO.AddDepartment(department);
        Console.WriteLine("Department added");
    }
    private Department InputDepartment()
    {
        Console.WriteLine("Enter the name of the department: ");
        string name = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter the name of the head of the department: ");
        string head = Console.ReadLine() ?? string.Empty;

        List<int> professors = [];

        return new Department(name, head, professors);
    }
    private void RemoveDepartment()
    {
        Console.WriteLine("Enter department id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Department? removedDepartment = _departmentDAO.RemoveDepartment(id);
        if (removedDepartment is null)
        {
            Console.WriteLine("Department not found");
            return;
        }

        Console.WriteLine("Department removed");
    }
    private void UpdateDepartment()
    {
        Console.WriteLine("Enter department id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Department department = InputDepartment();
        department.departmentID = id;
        Department? updatedDepartment = _departmentDAO.UpdateDepartment(department);
        if (updatedDepartment == null)
        {
            Console.WriteLine("Department not found");
            return;
        }

        Console.WriteLine("Department updated");
    }
    //****************************** Adrese ******************************
    private void ShowAllAddresses()
    {
        PrintAddresses(_addressDAO.GetAllAddresses());
    }
    private void PrintAddresses(List<Address> addresses)
    {
        Console.WriteLine("Addresses: ");
        string header = $"ID\t| Street \t | Number \t | Place \t | Country |";
        Console.WriteLine(header);
        foreach (Address s in addresses)
        {
            Console.WriteLine(s.id + " \t| "
                                        + s.street + " \t| "
                                        + s.streetNumber + " \t| "
                                        + s.place + " \t| "
                                        + s.country);
        }
    }
    private void AddAddress()
    {
        Address address = InputAddress();
        _addressDAO.AddAddress(address);
        Console.WriteLine("Address added");
    }
    private Address InputAddress()
    {
        Console.WriteLine("Enter the name of the street: ");
        string name = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter the street number: ");
        int street = ConsoleViewUtils.SafeInputInt();
        Console.WriteLine("Enter the place of residence: ");
        string place = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter the country of residence: ");
        string ctry = Console.ReadLine() ?? string.Empty;

        return new Address(name, street, place, ctry);
    }
    private void RemoveAddress()
    {
        Console.WriteLine("Enter address id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Address? removedAddress = _addressDAO.RemoveAddress(id);
        if (removedAddress is null)
        {
            Console.WriteLine("Address not found");
            return;
        }

        Console.WriteLine("Address removed");
    }
    private void UpdateAddress()
    {
        Console.WriteLine("Enter address id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Address address = InputAddress();
        address.id = id;
        Address? updatedAddress = _addressDAO.UpdateAddress(address);
        if (updatedAddress == null)
        {
            Console.WriteLine("Address not found");
            return;
        }

        Console.WriteLine("Address updated");
    }
    //****************************** Indeks ******************************
    private void ShowAllIndexes()
    {
        PrintIndexes(_indexDAO.GetAllIndexes());
    }
    private void PrintIndexes(List<Model.Index> indexes)
    {
        Console.WriteLine("Indexes: ");
        string header = $"ID\t| Major \t | Number \t | Year |";
        Console.WriteLine(header);
        foreach (Model.Index s in indexes)
        {
            Console.WriteLine(s.id + " \t| "
                                        + s.majorDesignation + " \t| "
                                        + s.enrollmentNumber + " \t| "
                                        + s.yearOfEnrollment);
        }
    }
    private void AddIndex()
    {
        Model.Index index = InputIndex();
        _indexDAO.AddIndex(index);
        Console.WriteLine("Index added");
    }
    private Model.Index InputIndex()
    {
        Console.WriteLine("Enter the major designation: ");
        string major = Console.ReadLine() ?? string.Empty;
        Console.WriteLine("Enter the number of enrollment: ");
        int number = ConsoleViewUtils.SafeInputInt();
        Console.WriteLine("Enter the year of enrollment: ");
        int year = ConsoleViewUtils.SafeInputInt();

        return new Model.Index(major, number, year);
    }
    private void RemoveIndex()
    {
        Console.WriteLine("Enter index id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Model.Index? removedIndex = _indexDAO.RemoveIndex(id);
        if (removedIndex is null)
        {
            Console.WriteLine("Index not found");
            return;
        }

        Console.WriteLine("Index removed");
    }
    private void UpdateIndex()
    {
        Console.WriteLine("Enter index id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Model.Index index = InputIndex();
        index.id = id;
        Model.Index? updatedIndex = _indexDAO.UpdateIndex(index);
        if (updatedIndex == null)
        {
            Console.WriteLine("Index not found");
            return;
        }

        Console.WriteLine("Index updated");
    }
    //****************************** Ocjene ******************************
    private void ShowAllGrades()
    {
        PrintGrades(_gradeDAO.GetAllGrades());
    }
    private void PrintGrades(List<Grade> grades)
    {
        Console.WriteLine("Grades: ");
        string header = $"ID\t| Student \t | Subject \t | Grade | Date";
        Console.WriteLine(header);
        foreach (Grade s in grades)
        {
            Console.WriteLine(s.id + " \t| "
                                        + s.student + " \t| "
                                        + s.subject + " \t| "
                                        + s.grade + " \t| "
                                        + s.examDate);
        }
    }
    private void AddGrade()
    {
        Grade grade = InputGrade();
        _gradeDAO.AddGrade(grade);
        Console.WriteLine("Grade added");
    }
    private Grade InputGrade()
    {
        Console.WriteLine("Enter the student ID: ");
        int student = ConsoleViewUtils.SafeInputInt();
        Console.WriteLine("Enter the subject ID : ");
        int subject = ConsoleViewUtils.SafeInputInt();
        Console.WriteLine("Enter the grade: ");
        int grade = ConsoleViewUtils.SafeInputInt();
        Console.WriteLine("Enter the date (dd.MM.yyyy.): ");
        DateOnly datum = ConsoleViewUtils.SafeInputDate();

        return new Grade(student, subject, grade, datum);
    }
    private void RemoveGrade()
    {
        Console.WriteLine("Enter grade id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Grade? removedGrade = _gradeDAO.RemoveGrade(id);
        if (removedGrade is null)
        {
            Console.WriteLine("Grade not found");
            return;
        }

        Console.WriteLine("Grade removed");
    }
    private void UpdateGrade()
    {
        Console.WriteLine("Enter grade id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Grade grade = InputGrade();
        grade.id = id;
        Grade? updatedGrade = _gradeDAO.UpdateGrade(grade);
        if (updatedGrade == null)
        {
            Console.WriteLine("Grade not found");
            return;
        }

        Console.WriteLine("Grade updated");
    }
}