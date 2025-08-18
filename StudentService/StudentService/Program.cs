using StudentService.Controllers;
using StudentService.Model;
using System;
using System.Globalization;
using Index = StudentService.Model.Index;

namespace StudentService;

internal static class Program
{
    private static AddressController _address = null!;
    private static StudentController _students = null!;
    private static ProfessorController _professors = null!;
    private static SubjectController _subjects = null!;
    private static DepartmentController _departments = null!;
    private static GradeController _grades = null!;
    private static FailedExamController _fails = null!;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        _address = new AddressController();
        _students = new StudentController();
        _professors = new ProfessorController();
        _subjects = new SubjectController();
        _departments = new DepartmentController();
        _grades = new GradeController();
        _fails = new FailedExamController();

        Console.WriteLine($"Students:   {_students.All().Count}");
        Console.WriteLine($"Professors: {_professors.All().Count}");
        Console.WriteLine($"Subjects:   {_subjects.All().Count}");
        Console.WriteLine($"Grades:     {_grades.All().Count}");
        Console.WriteLine($"Failed:     {_fails.All().Count}");
        Console.WriteLine();

        while (true)
        {
            Console.WriteLine("==== StudentService CLI ====");
            Console.WriteLine("1) Students");
            Console.WriteLine("2) Professors");
            Console.WriteLine("3) Subjects");
            Console.WriteLine("4) Departments");
            Console.WriteLine("5) Addresses");
            Console.WriteLine("6) Grades");
            Console.WriteLine("7) Failed exams");
            Console.WriteLine("----------------------------");
            Console.WriteLine("0) Exit");
            Console.Write("Select: ");
            var cmd = Console.ReadLine();

            Console.WriteLine();
            switch (cmd)
            {
                case "1": StudentMenu(); break;
                case "2": ProfessorMenu(); break;
                case "3": SubjectMenu(); break;
                case "4": DepartmentMenu(); break;
                case "5": AddressMenu(); break;
                case "6": GradeMenu(); break;
                case "7": FailedMenu(); break;
                case "0": return;
                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }

    #region Students
    private static void StudentMenu()
    {
        while (true)
        {
            Console.WriteLine("== Students ==");
            Console.WriteLine("1) List");
            Console.WriteLine("2) Details");
            Console.WriteLine("3) Add");
            Console.WriteLine("4) Edit");
            Console.WriteLine("5) Delete");
            Console.WriteLine("6) Add passed grade");
            Console.WriteLine("7) Add failed exam");
            Console.WriteLine("0) Back");
            Console.Write("Select: ");
            var c = Console.ReadLine();
            Console.WriteLine();

            if (c == "0") return;

            switch (c)
            {
                case "1":
                    foreach (var s in _students.All())
                        Console.WriteLine($"{s.Id,3} | {s.Index,-12} | {s.Surname} {s.Name} | year {s.CurrentYear} | avg {s.AvgGrade:F2}");
                    break;

                case "2":
                    {
                        var id = ReadInt("Student Id");
                        var s = _students.FindById(id);
                        if (s == null) { NotFound(); break; }
                        PrintStudent(s);
                        break;
                    }

                case "3":
                    {
                        var s = ReadStudent();
                        _students.Add(s);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    {
                        var id = ReadInt("Student Id");
                        var s = _students.FindById(id);
                        if (s == null) { NotFound(); break; }

                        Console.WriteLine("Leave empty to keep current value.");
                        UpdateStudentInPlace(s);
                        _students.Update(s);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "5":
                    {
                        var id = ReadInt("Student Id");
                        _students.Remove(id);
                        Console.WriteLine("Deleted (if existed).");
                        break;
                    }

                case "6":
                    {
                        var sid = ReadInt("Student Id");
                        var s = _students.FindById(sid);
                        if (s == null) { NotFound(); break; }

                        var subId = ReadInt("Subject Id");
                        var subj = _subjects.FindById(subId);
                        if (subj == null) { NotFound("Subject"); break; }

                        var value = ReadInt("Grade value (6-10)");
                        var date = ReadDate("Exam date (yyyy-MM-dd)");
                        _grades.Add(s, subj, value, date);
                        Console.WriteLine("Grade added.");
                        break;
                    }

                case "7":
                    {
                        var sid = ReadInt("Student Id");
                        var s = _students.FindById(sid);
                        if (s == null) { NotFound(); break; }

                        var subId = ReadInt("Subject Id");
                        var subj = _subjects.FindById(subId);
                        if (subj == null) { NotFound("Subject"); break; }

                        _fails.Add(s, subj);
                        Console.WriteLine("Failed exam added.");
                        break;
                    }

                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }

    private static Student ReadStudent()
    {
        var surname = ReadRequired("Surname");
        var name = ReadRequired("Name");
        var bdate = ReadDate("Birth date (yyyy-MM-dd)");
        var addrId = ReadInt("Address Id");
        var addr = _address.FindById(addrId) ?? new Address { Id = addrId }; 

        var phone = ReadRequired("Phone");
        var email = ReadRequired("Email");
        var indexS = ReadRequired("Index (e.g. RA-1/2021 or RA/1/2021)");
        var index = Index.Parse(indexS);

        var year = ReadInt("Current year (1-4)");
        var statusS = ReadRequired("Status (B = budget, S = self)");
        var status = (statusS.Trim().ToUpperInvariant() == "B") ? StatusFinance.BUDGET : StatusFinance.SELF_FINANCING;

        return new Student(surname, name, bdate, addr, phone, email, index, year, status);
    }

    private static void UpdateStudentInPlace(Student s)
    {
        s.Surname = ReadOptional("Surname", s.Surname);
        s.Name = ReadOptional("Name", s.Name);
        var bd = ReadOptional("Birth date (yyyy-MM-dd)", s.BDate.ToString("yyyy-MM-dd"));
        s.BDate = DateOnly.ParseExact(bd, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        var addrIdStr = ReadOptional("Address Id", s.Address?.Id.ToString() ?? "0");
        if (int.TryParse(addrIdStr, out var aid))
            s.Address = _address.FindById(aid) ?? new Address { Id = aid };

        s.PhoneNumber = ReadOptional("Phone", s.PhoneNumber);
        s.Email = ReadOptional("Email", s.Email);

        var indexStr = ReadOptional("Index", s.Index.ToString());
        s.Index = Index.Parse(indexStr);

        var yrStr = ReadOptional("Current year (1-4)", s.CurrentYear.ToString());
        if (int.TryParse(yrStr, out var yr)) s.CurrentYear = yr;

        var stStr = ReadOptional("Status (B/S)", s.Status == StatusFinance.BUDGET ? "B" : "S");
        s.Status = (stStr.Trim().ToUpperInvariant() == "B") ? StatusFinance.BUDGET : StatusFinance.SELF_FINANCING;
    }

    private static void PrintStudent(Student s)
    {
        Console.WriteLine($"{s.Id}: {s.Surname} {s.Name}");
        Console.WriteLine($"  Index    : {s.Index}");
        Console.WriteLine($"  Birth    : {s.BDate:yyyy-MM-dd}");
        Console.WriteLine($"  Address  : {s.Address?.Id} ({s.Address?.Street} {s.Address?.Num}, {s.Address?.City}, {s.Address?.Country})");
        Console.WriteLine($"  Phone    : {s.PhoneNumber}");
        Console.WriteLine($"  Email    : {s.Email}");
        Console.WriteLine($"  Year     : {s.CurrentYear}");
        Console.WriteLine($"  Status   : {s.Status}");
        Console.WriteLine($"  Avg/ESPB : {s.AvgGrade:F2} / {s.TotalESPB}");
        Console.WriteLine("  Passed:");
        foreach (var g in s.PassedExams)
            Console.WriteLine($"    - {g.Subject?.Id} {g.Subject?.Name} => {g.ValueOfGrade} ({g.ExamDate:yyyy-MM-dd})");
        Console.WriteLine("  Failed:");
        foreach (var f in s.FailedExams)
            Console.WriteLine($"    - {f.Subject?.Id} {f.Subject?.Name}");
    }
    #endregion

    #region Professors
    private static void ProfessorMenu()
    {
        while (true)
        {
            Console.WriteLine("== Professors ==");
            Console.WriteLine("1) List");
            Console.WriteLine("2) Details");
            Console.WriteLine("3) Add");
            Console.WriteLine("4) Edit");
            Console.WriteLine("5) Delete");
            Console.WriteLine("0) Back");
            Console.Write("Select: ");
            var c = Console.ReadLine();
            Console.WriteLine();

            if (c == "0") return;

            switch (c)
            {
                case "1":
                    foreach (var p in _professors.All())
                        Console.WriteLine($"{p.Id,3} | {p.Surname} {p.Name} | {p.Title} | email: {p.Email}");
                    break;

                case "2":
                    {
                        var id = ReadInt("Professor Id");
                        var p = _professors.FindById(id);
                        if (p == null) { NotFound(); break; }
                        Console.WriteLine($"{p.Id}: {p.Surname} {p.Name}");
                        Console.WriteLine($"  Title: {p.Title}  Years: {p.YearsOfService}");
                        Console.WriteLine($"  Email: {p.Email}  Phone: {p.PhoneNumber}");
                        Console.WriteLine($"  AddressId: {p.Address?.Id}");
                        Console.WriteLine("  Subjects:");
                        foreach (var s in p.Subjects) Console.WriteLine($"    - {s.Id} {s.Name}");
                        break;
                    }

                case "3":
                    {
                        var p = new Professor
                        {
                            Surname = ReadRequired("Surname"),
                            Name = ReadRequired("Name"),
                            DateOfBirth = ReadDate("Birth date (yyyy-MM-dd)"),
                            Address = _address.FindById(ReadInt("Address Id")),
                            PhoneNumber = ReadRequired("Phone"),
                            Email = ReadRequired("Email"),
                            SocSecNum = ReadRequired("SocSecNum"),
                            Title = ReadRequired("Title"),
                            YearsOfService = ReadInt("Years of service")
                        };
                        _professors.Add(p);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    {
                        var id = ReadInt("Professor Id");
                        var p = _professors.FindById(id);
                        if (p == null) { NotFound(); break; }

                        p.Surname = ReadOptional("Surname", p.Surname);
                        p.Name = ReadOptional("Name", p.Name);
                        p.Email = ReadOptional("Email", p.Email);
                        p.PhoneNumber = ReadOptional("Phone", p.PhoneNumber);
                        p.Title = ReadOptional("Title", p.Title);
                        var yos = ReadOptional("Years of service", p.YearsOfService.ToString());
                        if (int.TryParse(yos, out var i)) p.YearsOfService = i;

                        _professors.Update(p);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "5":
                    _professors.Remove(ReadInt("Professor Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region Subjects
    private static void SubjectMenu()
    {
        while (true)
        {
            Console.WriteLine("== Subjects ==");
            Console.WriteLine("1) List");
            Console.WriteLine("2) Details");
            Console.WriteLine("3) Add");
            Console.WriteLine("4) Edit");
            Console.WriteLine("5) Delete");
            Console.WriteLine("6) Assign professor");
            Console.WriteLine("7) Unassign professor");
            Console.WriteLine("0) Back");
            Console.Write("Select: ");
            var c = Console.ReadLine();
            Console.WriteLine();

            if (c == "0") return;

            switch (c)
            {
                case "1":
                    foreach (var s in _subjects.All())
                        Console.WriteLine($"{s.Id,3} | {s.id,-6} | {s.Name} | ESPB {s.Espb} | Y{s.YearOfStudy} | {s.Semester} | Prof:{s.Professor?.Id}");
                    break;

                case "2":
                    {
                        var id = ReadInt("Subject Id");
                        var s = _subjects.FindById(id);
                        if (s == null) { NotFound(); break; }
                        Console.WriteLine($"{s.Id}: {s.Name} ({s.id})");
                        Console.WriteLine($"  Semester: {s.Semester}  Year: {s.YearOfStudy}");
                        Console.WriteLine($"  ESPB: {s.Espb}  ProfessorId: {s.Professor?.Id}");
                        Console.WriteLine($"  Passed: {s.StudentsPassed.Count}, Failed: {s.StudentsFailled.Count}");
                        break;
                    }

                case "3":
                    {
                        var sub = new Subject
                        {
                            id = ReadRequired("Code"),
                            Name = ReadRequired("Name"),
                            Espb = ReadInt("ESPB"),
                            Semester = ReadRequired("Semester (Zimski/Letnji)"),
                            YearOfStudy = ReadInt("Year of study (1-4)")
                        };
                        var pid = ReadInt("Professor Id (0 = none)");
                        if (pid > 0) sub.Professor = _professors.FindById(pid);

                        _subjects.Add(sub);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    {
                        var id = ReadInt("Subject Id");
                        var s = _subjects.FindById(id);
                        if (s == null) { NotFound(); break; }

                        s.Name = ReadOptional("Name", s.Name);
                        s.id = ReadOptional("Code", s.id);
                        s.Semester = ReadOptional("Semester", s.Semester);
                        var espb = ReadOptional("ESPB", s.Espb.ToString());
                        if (int.TryParse(espb, out var e)) s.Espb = e;
                        var year = ReadOptional("Year of study", s.YearOfStudy.ToString());
                        if (int.TryParse(year, out var y)) s.YearOfStudy = y;

                        _subjects.Update(s);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "5":
                    _subjects.Remove(ReadInt("Subject Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                case "6":
                    {
                        var sid = ReadInt("Subject Id");
                        var s = _subjects.FindById(sid);
                        if (s == null) { NotFound("Subject"); break; }

                        var pid = ReadInt("Professor Id");
                        var p = _professors.FindById(pid);
                        if (p == null) { NotFound("Professor"); break; }

                        s.Professor = p;
                        _subjects.Update(s);
                        _professors.AddSubject(p.Id, s);
                        Console.WriteLine("Professor assigned.");
                        break;
                    }

                case "7":
                    {
                        var sid = ReadInt("Subject Id");
                        var s = _subjects.FindById(sid);
                        if (s == null) { NotFound("Subject"); break; }
                        if (s.Professor != null)
                        {
                            _professors.RemoveSubject(s.Professor.Id, s.Id);
                            _subjects.RemoveProfessor(s.Id);
                            s.Professor = null;
                            _subjects.Update(s);
                        }
                        Console.WriteLine("Professor unassigned.");
                        break;
                    }

                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region Departments
    private static void DepartmentMenu()
    {
        while (true)
        {
            Console.WriteLine("== Departments ==");
            Console.WriteLine("1) List");
            Console.WriteLine("2) Details");
            Console.WriteLine("3) Add");
            Console.WriteLine("4) Edit");
            Console.WriteLine("5) Delete");
            Console.WriteLine("6) Set boss (Head)");
            Console.WriteLine("0) Back");
            Console.Write("Select: ");
            var c = Console.ReadLine();
            Console.WriteLine();

            if (c == "0") return;

            switch (c)
            {
                case "1":
                    foreach (var d in _departments.All())
                        Console.WriteLine($"{d.Id,3} | {d.DepartmentName} | Boss: {d.DepartmentBoss?.Id}");
                    break;

                case "2":
                    {
                        var id = ReadInt("Department Id");
                        var d = _departments.FindById(id);
                        if (d == null) { NotFound(); break; }
                        Console.WriteLine($"{d.Id}: {d.DepartmentName}");
                        Console.WriteLine($"  Boss: {d.DepartmentBoss?.Id} {d.DepartmentBoss?.Surname} {d.DepartmentBoss?.Name}");
                        break;
                    }

                case "3":
                    {
                        var d = new Department
                        {
                            DepartmentName = ReadRequired("Name")
                        };
                        _departments.Add(d);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    {
                        var id = ReadInt("Department Id");
                        var d = _departments.FindById(id);
                        if (d == null) { NotFound(); break; }
                        d.DepartmentName = ReadOptional("Name", d.DepartmentName);
                        _departments.Update(d);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "5":
                    _departments.Remove(ReadInt("Department Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                case "6":
                    {
                        var id = ReadInt("Department Id");
                        var d = _departments.FindById(id);
                        if (d == null) { NotFound(); break; }
                        var pid = ReadInt("Professor Id (new boss)");
                        var p = _professors.FindById(pid);
                        if (p == null) { NotFound("Professor"); break; }
                        d.DepartmentBoss = p;
                        _departments.Update(d);
                        Console.WriteLine("Boss set.");
                        break;
                    }

                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region Addresses
    private static void AddressMenu()
    {
        while (true)
        {
            Console.WriteLine("== Addresses ==");
            Console.WriteLine("1) List");
            Console.WriteLine("2) Add");
            Console.WriteLine("3) Edit");
            Console.WriteLine("4) Delete");
            Console.WriteLine("0) Back");
            Console.Write("Select: ");
            var c = Console.ReadLine();
            Console.WriteLine();

            if (c == "0") return;

            switch (c)
            {
                case "1":
                    foreach (var a in _address.All())
                        Console.WriteLine($"{a.Id,3} | {a.Street} {a.Num}, {a.City}, {a.Country}");
                    break;

                case "2":
                    {
                        var a = new Address
                        {
                            Street = ReadRequired("Street"),
                            Num = ReadRequired("Number"),
                            City = ReadRequired("City"),
                            Country = ReadRequired("Country")
                        };
                        _address.Add(a);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "3":
                    {
                        var id = ReadInt("Address Id");
                        var a = _address.FindById(id);
                        if (a == null) { NotFound(); break; }
                        a.Street = ReadOptional("Street", a.Street);
                        a.Num = ReadOptional("Number", a.Num);
                        a.City = ReadOptional("City", a.City);
                        a.Country = ReadOptional("Country", a.Country);
                        _address.Update(a);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "4":
                    _address.Remove(ReadInt("Address Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region Grades
    private static void GradeMenu()
    {
        while (true)
        {
            Console.WriteLine("== Grades ==");
            Console.WriteLine("1) List all");
            Console.WriteLine("2) List for student");
            Console.WriteLine("3) Add");
            Console.WriteLine("4) Delete");
            Console.WriteLine("0) Back");
            Console.Write("Select: ");
            var c = Console.ReadLine();
            Console.WriteLine();

            if (c == "0") return;

            switch (c)
            {
                case "1":
                    foreach (var g in _grades.All())
                        Console.WriteLine($"{g.Id,3} | S:{g.Student?.Id} {g.Student?.Surname} {g.Student?.Name} | " +
                                          $"Sub:{g.Subject?.Id} {g.Subject?.Name} | {g.ValueOfGrade} | {g.ExamDate:yyyy-MM-dd}");
                    break;

                case "2":
                    {
                        var sid = ReadInt("Student Id");
                        foreach (var g in _grades.ForStudent(sid))
                            Console.WriteLine($"{g.Id,3} | {g.Subject?.Name} => {g.ValueOfGrade} ({g.ExamDate:yyyy-MM-dd})");
                        break;
                    }

                case "3":
                    {
                        var sid = ReadInt("Student Id");
                        var s = _students.FindById(sid);
                        if (s == null) { NotFound("Student"); break; }

                        var subId = ReadInt("Subject Id");
                        var subj = _subjects.FindById(subId);
                        if (subj == null) { NotFound("Subject"); break; }

                        var value = ReadInt("Grade value (6-10)");
                        var date = ReadDate("Exam date (yyyy-MM-dd)");

                        _grades.Add(s, subj, value, date);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    _grades.Remove(ReadInt("Grade Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region Failed Exams
    private static void FailedMenu()
    {
        while (true)
        {
            Console.WriteLine("== Failed exams ==");
            Console.WriteLine("1) List all");
            Console.WriteLine("2) List for student");
            Console.WriteLine("3) Add");
            Console.WriteLine("4) Delete");
            Console.WriteLine("0) Back");
            Console.Write("Select: ");
            var c = Console.ReadLine();
            Console.WriteLine();

            if (c == "0") return;

            switch (c)
            {
                case "1":
                    foreach (var f in _fails.All())
                        Console.WriteLine($"{f.Id,3} | S:{f.Student?.Id} {f.Student?.Surname} {f.Student?.Name} | Sub:{f.Subject?.Id} {f.Subject?.Name}");
                    break;

                case "2":
                    {
                        var sid = ReadInt("Student Id");
                        foreach (var f in _fails.getFaieldExamsForStudent(sid))
                            Console.WriteLine($"{f.Id,3} | Sub:{f.Subject?.Id} {f.Subject?.Name}");
                        break;
                    }

                case "3":
                    {
                        var sid = ReadInt("Student Id");
                        var s = _students.FindById(sid);
                        if (s == null) { NotFound("Student"); break; }

                        var subId = ReadInt("Subject Id");
                        var subj = _subjects.FindById(subId);
                        if (subj == null) { NotFound("Subject"); break; }

                        _fails.Add(s, subj);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    _fails.Remove(ReadInt("FailedExam Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }
    #endregion

    #region Helpers
    private static void NotFound(string what = "Entity") => Console.WriteLine($"{what} not found.");

    private static int ReadInt(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (int.TryParse(s, out var v)) return v;
            Console.WriteLine("Invalid integer. Try again.");
        }
    }

    private static string ReadRequired(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.WriteLine("Value required.");
        }
    }

    private static string ReadOptional(string label, string current)
    {
        Console.Write($"{label} [{current}]: ");
        var s = Console.ReadLine();
        return string.IsNullOrEmpty(s) ? current : s;
    }

    private static DateOnly ReadDate(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s) &&
                DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d;

            Console.WriteLine("Invalid date. Expected yyyy-MM-dd.");
        }
    }
    #endregion
}
