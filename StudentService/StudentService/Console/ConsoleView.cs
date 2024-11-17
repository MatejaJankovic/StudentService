using StudentService.DAO;
using StudentService.Model;
using System.Text;

namespace StudentService.Console;

class ConsoleView
{
    private readonly StudentDAO _studentDAO;
    private readonly ProfessorDAO _professorDAO;
    private readonly SubjectDAO _subjectDAO;
    private readonly DepartmentDAO _departmentDAO;
    private readonly IndexDAO _indexDAO;
    private readonly AddressDAO _addressDAO;
    private readonly GradeDAO _gradeDAO;

    public ConsoleView( StudentDAO studentDAO, 
                        ProfessorDAO professorDAO, 
                        SubjectDAO subjectDAO, 
                        DepartmentDAO departmentDAO,
                        IndexDAO indexDAO,
                        AddressDAO addressDAO,
                        GradeDAO gradeDAO)
    {
        this._studentDAO = studentDAO;
        this._professorDAO = professorDAO;  
        this._subjectDAO = subjectDAO;
        this._departmentDAO = departmentDAO;
        this._indexDAO = indexDAO;
        this._addressDAO = addressDAO;
        this._gradeDAO = gradeDAO;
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
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Students");
        System.Console.WriteLine("2: Professors");
        System.Console.WriteLine("3: Subjects");
        System.Console.WriteLine("4: Departments");
        System.Console.WriteLine("5: Addresses");
        System.Console.WriteLine("6: Indexes");
        System.Console.WriteLine("7: Grades");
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
    private void ShowDepartmentsMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show all departments");
        System.Console.WriteLine("2: Add department");
        System.Console.WriteLine("3: Update department");
        System.Console.WriteLine("4: Remove department");
        System.Console.WriteLine("0: Close");
    }
    private void ShowAddressesMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show all addresses");
        System.Console.WriteLine("2: Add address");
        System.Console.WriteLine("3: Update address");
        System.Console.WriteLine("4: Remove address");
        System.Console.WriteLine("0: Close");
    }
    private void ShowIndexesMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show all indexes");
        System.Console.WriteLine("2: Add index");
        System.Console.WriteLine("3: Update index");
        System.Console.WriteLine("4: Remove index");
        System.Console.WriteLine("0: Close");
    }
    private void ShowGradesMenu()
    {
        System.Console.WriteLine("\nChoose an option: ");
        System.Console.WriteLine("1: Show all grades");
        System.Console.WriteLine("2: Add grade");
        System.Console.WriteLine("3: Update grade");
        System.Console.WriteLine("4: Remove grade");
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
        //Postaviti ID profesora predmeta na -1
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
    //****************************** Katedre ******************************
    private void ShowAllDepartments()
    {
        PrintDepartments(_departmentDAO.GetAllDepartments());
    }
    private void PrintDepartments(List<Department> departments)
    {
        System.Console.WriteLine("Departments: ");
        string header = $"ID {"",6} | Name {"",15} | HeadOfDept {"",2} |";
        System.Console.WriteLine(header);
        foreach (Department s in departments)
        {
            System.Console.WriteLine(s.departmentID + " | " + s.departmentName + " | " + s.headOfTheDepartment + " |");
        }
    }
    private void AddDepartment()
    {
        Department department = InputDepartment();
        _departmentDAO.AddDepartment(department);
        System.Console.WriteLine("Department added");
    }
    private Department InputDepartment()
    {
        System.Console.WriteLine("Enter the name of the department: ");
        string name = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter the name of the head of the department: ");
        string head = System.Console.ReadLine() ?? string.Empty;

        List<int> professors = [];

        return new Department(name, head, professors);
    }
    private void RemoveDepartment()
    {
        System.Console.WriteLine("Enter department id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Department? removedDepartment = _departmentDAO.RemoveDepartment(id);
        if (removedDepartment is null)
        {
            System.Console.WriteLine("Department not found");
            return;
        }

        System.Console.WriteLine("Department removed");
    }
    private void UpdateDepartment()
    {
        System.Console.WriteLine("Enter department id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Department department = InputDepartment();
        department.departmentID = id;
        Department? updatedDepartment = _departmentDAO.UpdateDepartment(department);
        if (updatedDepartment == null)
        {
            System.Console.WriteLine("Department not found");
            return;
        }

        System.Console.WriteLine("Department updated");
    }
    //****************************** Adrese ******************************
    private void ShowAllAddresses()
    {
        PrintAddresses(_addressDAO.GetAllAddresses());
    }
    private void PrintAddresses(List<Address> addresses)
    {
        System.Console.WriteLine("Addresses: ");
        string header = $"ID\t| Street \t | Number \t | Place \t | Country |";
        System.Console.WriteLine(header);
        foreach (Address s in addresses)
        {
            System.Console.WriteLine(   s.id + " \t| " 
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
        System.Console.WriteLine("Address added");
    }
    private Address InputAddress()
    {
        System.Console.WriteLine("Enter the name of the street: ");
        string name = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter the street number: ");
        int street = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("Enter the place of residence: ");
        string place = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter the country of residence: ");
        string ctry = System.Console.ReadLine() ?? string.Empty;

        return new Address(name, street, place, ctry);
    }
    private void RemoveAddress()
    {
        System.Console.WriteLine("Enter address id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Address? removedAddress = _addressDAO.RemoveAddress(id);
        if (removedAddress is null)
        {
            System.Console.WriteLine("Address not found");
            return;
        }

        System.Console.WriteLine("Address removed");
    }
    private void UpdateAddress()
    {
        System.Console.WriteLine("Enter address id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Address address = InputAddress();
        address.id = id;
        Address? updatedAddress = _addressDAO.UpdateAddress(address);
        if (updatedAddress == null)
        {
            System.Console.WriteLine("Address not found");
            return;
        }

        System.Console.WriteLine("Address updated");
    }
    //****************************** Indeks ******************************
    private void ShowAllIndexes()
    {
        PrintIndexes(_indexDAO.GetAllIndexes());
    }
    private void PrintIndexes(List<Model.Index> indexes)
    {
        System.Console.WriteLine("Indexes: ");
        string header = $"ID\t| Major \t | Number \t | Year |";
        System.Console.WriteLine(header);
        foreach (Model.Index s in indexes)
        {
            System.Console.WriteLine(s.id + " \t| "
                                        + s.majorDesignation + " \t| "
                                        + s.enrollmentNumber + " \t| "
                                        + s.yearOfEnrollment);
        }
    }
    private void AddIndex()
    {
        Model.Index index = InputIndex();
        _indexDAO.AddIndex(index);
        System.Console.WriteLine("Index added");
    }
    private Model.Index InputIndex()
    {
        System.Console.WriteLine("Enter the major designation: ");
        string major = System.Console.ReadLine() ?? string.Empty;
        System.Console.WriteLine("Enter the number of enrollment: ");
        int number = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("Enter the year of enrollment: ");
        int year = ConsoleViewUtils.SafeInputInt();

        return new Model.Index(major, number, year);
    }
    private void RemoveIndex()
    {
        System.Console.WriteLine("Enter index id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Model.Index? removedIndex = _indexDAO.RemoveIndex(id);
        if (removedIndex is null)
        {
            System.Console.WriteLine("Index not found");
            return;
        }

        System.Console.WriteLine("Index removed");
    }
    private void UpdateIndex()
    {
        System.Console.WriteLine("Enter index id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Model.Index index = InputIndex();
        index.id = id;
        Model.Index? updatedIndex = _indexDAO.UpdateIndex(index);
        if (updatedIndex == null)
        {
            System.Console.WriteLine("Index not found");
            return;
        }

        System.Console.WriteLine("Index updated");
    }
    //****************************** Ocjene ******************************
    private void ShowAllGrades()
    {
        PrintGrades(_gradeDAO.GetAllGrades());
    }
    private void PrintGrades(List<Grade> grades)
    {
        System.Console.WriteLine("Grades: ");
        string header = $"ID\t| Student \t | Subject \t | Grade | Date";
        System.Console.WriteLine(header);
        foreach (Grade s in grades)
        {
            System.Console.WriteLine(s.id + " \t| "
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
        System.Console.WriteLine("Grade added");
    }
    private Grade InputGrade()
    {
        System.Console.WriteLine("Enter the student ID: ");
        int student = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("Enter the subject ID : ");
        int subject = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("Enter the grade: ");
        int grade = ConsoleViewUtils.SafeInputInt();
        System.Console.WriteLine("Enter the date (dd.MM.yyyy.): ");
        DateTime datum = ConsoleViewUtils.SafeInputDate();

        return new Grade(student, subject, grade, datum);
    }
    private void RemoveGrade()
    {
        System.Console.WriteLine("Enter grade id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Grade? removedGrade = _gradeDAO.RemoveGrade(id);
        if (removedGrade is null)
        {
            System.Console.WriteLine("Grade not found");
            return;
        }

        System.Console.WriteLine("Grade removed");
    }
    private void UpdateGrade()
    {
        System.Console.WriteLine("Enter grade id: ");
        int id = ConsoleViewUtils.SafeInputInt();
        Grade grade = InputGrade();
        grade.id = id;
        Grade? updatedGrade = _gradeDAO.UpdateGrade(grade);
        if (updatedGrade == null)
        {
            System.Console.WriteLine("Grade not found");
            return;
        }

        System.Console.WriteLine("Grade updated");
    }
}