using StudentService.Controllers;
using StudentService.Model;
using System;
using System.Globalization;
using StudentService.Utils;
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
                        var id = Helpers.ReadInt("Student Id");
                        var s = _students.FindById(id);
                        if (s == null) { Helpers.NotFound(); break; }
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
                        var id = Helpers.ReadInt("Student Id");
                        var s = _students.FindById(id);
                        if (s == null) { Helpers.NotFound(); break; }

                        Console.WriteLine("Leave empty to keep current value.");
                        UpdateStudentInPlace(s);
                        _students.Update(s);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "5":
                    {
                        var id = Helpers.ReadInt("Student Id");
                        _students.Remove(id);
                        Console.WriteLine("Deleted (if existed).");
                        break;
                    }

                case "6":
                    {
                        var sid = Helpers.ReadInt("Student Id");
                        var stud = _students.FindById(sid);
                        if (stud == null) { Helpers.NotFound(); break; }

                        var subId = Helpers.ReadInt("Subject Id");
                        var subj = _subjects.FindById(subId);
                        if (subj == null) { Helpers.NotFound("Subject"); break; }

                        var value = Helpers.ReadInt("Grade value (6-10)");
                        var date = Helpers.ReadDate("Exam date (yyyy-MM-dd)");
                        _grades.Add(stud, subj, value, date);
                        Console.WriteLine("Grade added.");
                        break;
                    }

                case "7":
                    {
                        var sid = Helpers.ReadInt("Student Id");
                        var stud = _students.FindById(sid);
                        if (stud == null) { Helpers.NotFound(); break; }

                        var subId = Helpers.ReadInt("Subject Id");
                        var subj = _subjects.FindById(subId);
                        if (subj == null) { Helpers.NotFound("Subject"); break; }

                        _fails.Add(stud, subj);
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
        var surname = Helpers.ReadRequired("Surname");
        var name = Helpers.ReadRequired("Name");
        var bdate = Helpers.ReadDate("Birth date (yyyy-MM-dd)");

        // Address MUST exist -> nema null warn-ova
        var addr = Helpers.Require("Address Id", _address.FindById);

        var phone = Helpers.ReadRequired("Phone");
        var email = Helpers.ReadRequired("Email");
        var indexS = Helpers.ReadRequired("Index (e.g. RA-1/2021 or RA/1/2021)");
        var index = Index.Parse(indexS);

        var year = Helpers.ReadInt("Current year (1-4)");
        var statusS = Helpers.ReadRequired("Status (B = budget, S = self)");
        var status = (statusS.Trim().ToUpperInvariant() == "B") ? StatusFinance.BUDGET : StatusFinance.SELF_FINANCING;

        return new Student(surname, name, bdate, addr, phone, email, index, year, status);
    }

    private static void UpdateStudentInPlace(Student s)
    {
        s.Surname = Helpers.ReadOptional("Surname", s.Surname);
        s.Name = Helpers.ReadOptional("Name", s.Name);

        var bd = Helpers.ReadOptional("Birth date (yyyy-MM-dd)", s.BDate.ToString("yyyy-MM-dd"));
        s.BDate = DateOnly.ParseExact(bd, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        var addrIdStr = Helpers.ReadOptional("Address Id", s.Address?.Id.ToString() ?? "0");
        if (int.TryParse(addrIdStr, out var aid))
            s.Address = _address.FindById(aid) ?? new Address { Id = aid };

        s.PhoneNumber = Helpers.ReadOptional("Phone", s.PhoneNumber);
        s.Email = Helpers.ReadOptional("Email", s.Email);

        var indexStr = Helpers.ReadOptional("Index", s.Index.ToString());
        s.Index = Index.Parse(indexStr);

        var yrStr = Helpers.ReadOptional("Current year (1-4)", s.CurrentYear.ToString());
        if (int.TryParse(yrStr, out var yr)) s.CurrentYear = yr;

        var stStr = Helpers.ReadOptional("Status (B/S)", s.Status == StatusFinance.BUDGET ? "B" : "S");
        s.Status = (stStr.Trim().ToUpperInvariant() == "B") ? StatusFinance.BUDGET : StatusFinance.SELF_FINANCING;
    }

    private static void PrintStudent(Student s)
    {
        Console.WriteLine($"{s.Id}: {s.Surname} {s.Name}");
        Console.WriteLine($"  Index    : {s.Index}");
        Console.WriteLine($"  Birth    : {s.BDate:yyyy-MM-dd}");
        Console.WriteLine($"  Address  : {s.Address?.Id} ({s.Address?.Street} {s.Address?.Number}, {s.Address?.City}, {s.Address?.Country})");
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
                        var id = Helpers.ReadInt("Professor Id");
                        var p = _professors.FindById(id);
                        if (p == null) { Helpers.NotFound(); break; }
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
                            Surname = Helpers.ReadRequired("Surname"),
                            Name = Helpers.ReadRequired("Name"),
                            DateOfBirth = Helpers.ReadDate("Birth date (yyyy-MM-dd)"),
                            Address = Helpers.Require("Address Id", _address.FindById),
                            PhoneNumber = Helpers.ReadRequired("Phone"),
                            Email = Helpers.ReadRequired("Email"),
                            SocSecNum = Helpers.ReadRequired("SocSecNum"),
                            Title = Helpers.ReadRequired("Title"),
                            YearsOfService = Helpers.ReadInt("Years of service")
                        };
                        _professors.Add(p);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    {
                        var id = Helpers.ReadInt("Professor Id");
                        var p = _professors.FindById(id);
                        if (p == null) { Helpers.NotFound(); break; }

                        p.Surname = Helpers.ReadOptional("Surname", p.Surname);
                        p.Name = Helpers.ReadOptional("Name", p.Name);
                        p.Email = Helpers.ReadOptional("Email", p.Email);
                        p.PhoneNumber = Helpers.ReadOptional("Phone", p.PhoneNumber);
                        p.Title = Helpers.ReadOptional("Title", p.Title);
                        var yos = Helpers.ReadOptional("Years of service", p.YearsOfService.ToString());
                        if (int.TryParse(yos, out var i)) p.YearsOfService = i;

                        _professors.Update(p);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "5":
                    _professors.Remove(Helpers.ReadInt("Professor Id"));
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
                        var id = Helpers.ReadInt("Subject Id");
                        var s = _subjects.FindById(id);
                        if (s == null) { Helpers.NotFound(); break; }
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
                            id = Helpers.ReadRequired("Code"),
                            Name = Helpers.ReadRequired("Name"),
                            Espb = Helpers.ReadInt("ESPB"),
                            Semester = Helpers.ReadRequired("Semester (Zimski/Letnji)"),
                            YearOfStudy = Helpers.ReadInt("Year of study (1-4)")
                        };
                        var pid = Helpers.ReadInt("Professor Id (0 = none)");
                        if (pid > 0) sub.Professor = _professors.FindById(pid);

                        _subjects.Add(sub);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    {
                        var id = Helpers.ReadInt("Subject Id");
                        var s = _subjects.FindById(id);
                        if (s == null) { Helpers.NotFound(); break; }

                        s.Name = Helpers.ReadOptional("Name", s.Name);
                        s.id = Helpers.ReadOptional("Code", s.id);
                        s.Semester = Helpers.ReadOptional("Semester", s.Semester);
                        var espb = Helpers.ReadOptional("ESPB", s.Espb.ToString());
                        if (int.TryParse(espb, out var e)) s.Espb = e;
                        var year = Helpers.ReadOptional("Year of study", s.YearOfStudy.ToString());
                        if (int.TryParse(year, out var y)) s.YearOfStudy = y;

                        _subjects.Update(s);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "5":
                    _subjects.Remove(Helpers.ReadInt("Subject Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                case "6":
                    {
                        var sid = Helpers.ReadInt("Subject Id");
                        var s = _subjects.FindById(sid);
                        if (s == null) { Helpers.NotFound("Subject"); break; }

                        var pid = Helpers.ReadInt("Professor Id");
                        var p = _professors.FindById(pid);
                        if (p == null) { Helpers.NotFound("Professor"); break; }

                        s.Professor = p;
                        _subjects.Update(s);
                        _professors.AddSubject(p.Id, s);
                        Console.WriteLine("Professor assigned.");
                        break;
                    }

                case "7":
                    {
                        var sid = Helpers.ReadInt("Subject Id");
                        var s = _subjects.FindById(sid);
                        if (s == null) { Helpers.NotFound("Subject"); break; }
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
                        var id = Helpers.ReadInt("Department Id");
                        var d = _departments.FindById(id);
                        if (d == null) { Helpers.NotFound(); break; }
                        Console.WriteLine($"{d.Id}: {d.DepartmentName}");
                        Console.WriteLine($"  Boss: {d.DepartmentBoss?.Id} {d.DepartmentBoss?.Surname} {d.DepartmentBoss?.Name}");
                        break;
                    }

                case "3":
                    {
                        var d = new Department { DepartmentName = Helpers.ReadRequired("Name") };
                        _departments.Add(d);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    {
                        var id = Helpers.ReadInt("Department Id");
                        var d = _departments.FindById(id);
                        if (d == null) { Helpers.NotFound(); break; }
                        d.DepartmentName = Helpers.ReadOptional("Name", d.DepartmentName);
                        _departments.Update(d);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "5":
                    _departments.Remove(Helpers.ReadInt("Department Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                case "6":
                    {
                        var id = Helpers.ReadInt("Department Id");
                        var d = _departments.FindById(id);
                        if (d == null) { Helpers.NotFound(); break; }
                        var p = Helpers.Require("Professor Id (new boss)", _professors.FindById);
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
                        Console.WriteLine($"{a.Id,3} | {a.Street} {a.Number}, {a.City}, {a.Country}");
                    break;

                case "2":
                    {
                        var a = new Address
                        {
                            Street = Helpers.ReadRequired("Street"),
                            Number = Helpers.ReadRequired("Number"),
                            City = Helpers.ReadRequired("City"),
                            Country = Helpers.ReadRequired("Country")
                        };
                        _address.Add(a);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "3":
                    {
                        var id = Helpers.ReadInt("Address Id");
                        var a = _address.FindById(id);
                        if (a == null) { Helpers.NotFound(); break; }
                        a.Street = Helpers.ReadOptional("Street", a.Street);
                        a.Number = Helpers.ReadOptional("Number", a.Number);
                        a.City = Helpers.ReadOptional("City", a.City);
                        a.Country = Helpers.ReadOptional("Country", a.Country);
                        _address.Update(a);
                        Console.WriteLine("Saved.");
                        break;
                    }

                case "4":
                    _address.Remove(Helpers.ReadInt("Address Id"));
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
                        var sid = Helpers.ReadInt("Student Id");
                        foreach (var g in _grades.ForStudent(sid))
                            Console.WriteLine($"{g.Id,3} | {g.Subject?.Name} => {g.ValueOfGrade} ({g.ExamDate:yyyy-MM-dd})");
                        break;
                    }

                case "3":
                    {
                        var stud = Helpers.Require("Student Id", _students.FindById);
                        var subj = Helpers.Require("Subject Id", _subjects.FindById);
                        var value = Helpers.ReadInt("Grade value (6-10)");
                        var date = Helpers.ReadDate("Exam date (yyyy-MM-dd)");
                        _grades.Add(stud, subj, value, date);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    _grades.Remove(Helpers.ReadInt("Grade Id"));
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
                        var sid = Helpers.ReadInt("Student Id");
                        foreach (var f in _fails.getFaieldExamsForStudent(sid))
                            Console.WriteLine($"{f.Id,3} | Sub:{f.Subject?.Id} {f.Subject?.Name}");
                        break;
                    }

                case "3":
                    {
                        var stud = Helpers.Require("Student Id", _students.FindById);
                        var subj = Helpers.Require("Subject Id", _subjects.FindById);
                        _fails.Add(stud, subj);
                        Console.WriteLine("Added.");
                        break;
                    }

                case "4":
                    _fails.Remove(Helpers.ReadInt("FailedExam Id"));
                    Console.WriteLine("Deleted (if existed).");
                    break;

                default: Console.WriteLine("Unknown option."); break;
            }
            Console.WriteLine();
        }
    }
    #endregion
}
