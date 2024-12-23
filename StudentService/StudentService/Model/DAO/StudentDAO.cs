using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;
using System.Xml.Linq;
using Index = StudentService.Model.Index;

namespace StudentService.DAO;

public class StudentDAO
{
    private List<Student> _students;
    private readonly List<Subject> _subjects;

    private readonly Storage<Student> _studentStorage;
    private readonly Storage<Subject> _subjectStorage;

    public Observable StudentObservable;
    public StudentDAO()
    {
        _studentStorage = new Storage<Student>("students.txt");
        _students = _studentStorage.Load();
        StudentObservable = new Observable();

        _subjectStorage = new Storage<Subject>("subjects.txt");
        _subjects = _subjectStorage.Load();
    }

    private int GenerateStudentId()
    {
        if (_students.Count == 0)
            return 0;
        return _students.Max(s => s.id) + 1;
    }

    public Student AddStudent(Student student)
    {
        student.id = GenerateStudentId();
        _students.Add(student);
        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
        return student;
    }

    public void AddGradeForStudent(Grade grade)
    {
        Student s = _students.Find(student => student.id == grade.studentID)!;
        s.grades.Add(grade);
        s.uncompletedSubjects.Remove(grade.subject);
        s.SetAverageGrade();

        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
    }

    public void RemoveGradeForStudent(Grade grade)
    {
        Student s = _students.Find(student => student.id == grade.studentID)!;
        s.grades.Remove(grade);
        s.uncompletedSubjects.Add(grade.subject);
        s.SetAverageGrade();

        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();

    }

    public Student? UpdateStudent(Student student)
    {
        Student? oldStudent = GetStudentById(student.id);
        if (oldStudent is null) return null;

        oldStudent.surname = student.surname;
        oldStudent.name = student.name;
        oldStudent.birthDate = student.birthDate;
        oldStudent.address = student.address;
        oldStudent.index = student.index;
        oldStudent.phoneNumber = student.phoneNumber;
        oldStudent.emailAddress = student.emailAddress;
        oldStudent.yearOfStudy = student.yearOfStudy;
        oldStudent.status = student.status;
        oldStudent.averageGrade = student.averageGrade;

        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
        return oldStudent;
    }

    public Student? RemoveStudent(int id)
    {
        Student? student = GetStudentById(id);
        if (student == null)
            return null;

        if (student.uncompletedSubjects.Count != 0 || student.grades.Count != 0)
        {
            System.Console.WriteLine("Cannot remove student that has subject/s or grade/s!\nRemove them first and then you can remove student.");
            Student stud = new Student();
            stud.id = -1;
            return stud;
        }

        _students.Remove(student);
        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
        return student;
    }

    public Subject? RemoveSubjectForStudent(int studentid, int subjectid, StudentSubjectDAO studentSubjectDao)
    {
        Student? student = GetStudentById(studentid);
        if (student == null)
            return null;
        Subject? subject = student.uncompletedSubjects.Find(s => s.id == subjectid);
        if (subject == null)
            return null;
        student.uncompletedSubjects.Remove(subject);
        studentSubjectDao.RemoveStudentSubject(studentid, subjectid);
        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
        return subject;
    }

    public void AddSubjectsForStudent(List<Subject> subjects, int id)
    {
        _students.Find(student => student.id == id)!.uncompletedSubjects = subjects;
        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
    }

    public void AddSubjectForStudent(int subjectid, int studentid)
    {
        Subject subject = _subjects.Find(subject => subject.id == subjectid);
        _students.Find(student => student.id == studentid)!.uncompletedSubjects.Add(subject);
        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
    }
    public void SaveStudents()
    {
        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
    }

    public Student? GetStudentById(int id)
    {
        return _students.Find(s => s.id == id);
    }
    public List<Student> GetAllStudents()
    {
        return _students;
    }
    public void NotifyObservers()
    {
        StudentObservable.NotifyObservers();
    }

    public List<Student>? FindStudentByText(string text)
    {
        string[] inputs = text.Split(',');
        if (inputs.Length == 1)
        {
            string surname = inputs[0];
            return _students.FindAll(student => student.surname.Equals(surname, StringComparison.OrdinalIgnoreCase));
        }
        else if (inputs.Length == 2)
        {
            string surname = inputs[0];
            string name = inputs[1].Trim();
            return _students.FindAll(student => student.surname.Equals(surname, StringComparison.OrdinalIgnoreCase) && student.name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        else if (inputs.Length == 3)
        {
            string[] indexes = inputs[0].Split("-");
            if (indexes.Length != 3) return null;
            string designation = indexes[0];
            int num;
            int year;

            string name = inputs[1].Trim();
            string surname = inputs[2].Trim();

            if (int.TryParse(indexes[1], out num) && int.TryParse(indexes[2], out year))
                return _students.FindAll(student => student.index.enrollmentYear == year && student.index.enrollmentNumber == num && student.index.studyProgrammeDesignation.Equals(designation, StringComparison.OrdinalIgnoreCase) && student.name.Equals(name, StringComparison.OrdinalIgnoreCase) && student.surname.Equals(surname, StringComparison.OrdinalIgnoreCase));
        }
        return null;
    }

    public void SortStudents(string columnname, int sortDirection)
    {
        switch (columnname)
        {
            case "index":
                _students = _students.OrderBy(s => s.index.studyProgrammeDesignation).ThenBy(s => s.index.enrollmentYear).ThenBy(s => s.index.enrollmentNumber).ToList();
                break;
            case "name":
                _students = _students.OrderBy(s => s.name).ToList();
                break;
            case "surname":
                _students = _students.OrderBy(s => s.surname).ToList();
                break;
            case "yearOfStudy":
                _students = _students.OrderBy(s => s.yearOfStudy).ThenBy(s => s.name).ToList();
                break;
            case "status":
                _students = _students.OrderBy(s => s.status).ThenBy(s => s.name).ToList();
                break;
            case "averageGrade":
                _students = _students.OrderBy(s => s.averageGrade).ThenBy(s => s.name).ToList();
                break;
        }

        if (sortDirection == 1)
        {
            _students.Reverse();
        }

        _studentStorage.Save(_students);
        StudentObservable.NotifyObservers();
    }

    public List<Student> GetSortedSearchedSubjects(List<int> ids)
    {
        List<Student> retVal = new List<Student>();
        foreach (int id in ids)
        {
            Student? student = _students.Find(s => s.id == id);
            if (student != null)
            {
                retVal.Add(student);
            }
        }

        return retVal;
    }

}