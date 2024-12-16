using StudentService.Model;
using StudentService.Storage;
using StudentService.Observer;

namespace StudentService.Model.DAO;

public class StudentDAO
{
    private readonly List<Student> _students;
    private readonly Storage<Student> _storage;

    public SubjectO StudentSubjectO;

    public StudentDAO()
    {
        _storage = new Storage<Student>("students.txt");
        _students = _storage.Load();
        StudentSubjectO = new SubjectO();
    }

    private int GenerateId()
    {
        if (_students.Count == 0) return 0;
        return _students[^1].id + 1;
    }

    public Student AddStudent(Student student)
    {
        student.id = GenerateId();
        _students.Add(student);
        _storage.Save(_students);
        StudentSubjectO.NotifyObservers();
        return student;
    }

    public Student? UpdateStudent(Student student)
    {
        Student? oldStudent = GetStudentById(student.id);
        if (oldStudent is null) return null;

        oldStudent.id = student.id;
        oldStudent.surname = student.surname;
        oldStudent.name = student.name;
        oldStudent.address = student.address;
        oldStudent.birthDate = student.birthDate;
        oldStudent.emailAddress = student.emailAddress;
        oldStudent.phoneNumber = student.phoneNumber;
        oldStudent.indexNumber = student.indexNumber;
        oldStudent.yearOfStudy = student.yearOfStudy;
        oldStudent.status = student.status;
        oldStudent.averageGrade = student.averageGrade;
        oldStudent.completedSubjectsGrades = student.completedSubjectsGrades;
        oldStudent.uncompletedSubjects = student.uncompletedSubjects;

        _storage.Save(_students);
        StudentSubjectO.NotifyObservers();
        return oldStudent;
    }

    public Student? RemoveStudent(int id)
    {
        Student? student = GetStudentById(id);
        if (student == null) return null;

        _students.Remove(student);
        _storage.Save(_students);
        StudentSubjectO.NotifyObservers();
        return student;
    }

    private Student? GetStudentById(int id)
    {
        return _students.Find(v => v.id == id);
    }

    public List<Student> GetAllStudents()
    {
        return _students;
    }
}
