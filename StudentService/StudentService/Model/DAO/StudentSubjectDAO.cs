using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;
using StudentServices.Model;
using System.ComponentModel;

namespace StudentService.Model.DAO;

public class StudentSubjectDAO
{
    private readonly List<StudentSubject> _studentSubject;
    private readonly Storage<StudentSubject> _studentSubjectStorage;
    private readonly Storage<Grade> _gradeStorage;
    private readonly List<Grade> _grade;

    private StudentDAO _studentDAO;
    private SubjectDAO _subjectDAO;

    public Observable StudentSubjectObservable;
    public StudentSubjectDAO(StudentDAO studentDAO, SubjectDAO subjectDAO)
    {
        _studentSubjectStorage = new Storage<StudentSubject>("studentSubject.txt");
        _studentSubject = _studentSubjectStorage.Load();
        _gradeStorage = new Storage<Grade>("grades.txt");
        _grade = _gradeStorage.Load();
        StudentSubjectObservable = new Observable();

        _studentDAO = studentDAO;
        _subjectDAO = subjectDAO;

        HashSet<Student> studentsForSubject = new HashSet<Student>();
        HashSet<Subject> subjectsForStudent = new HashSet<Subject>();

        foreach (Student student in studentDAO.GetAllStudents())
        {
            foreach (Subject subject in subjectDAO.GetAllSubjects())
            {
                foreach (StudentSubject ss in _studentSubject)
                {
                    if (subject.id == ss.subjectID && student.id == ss.studentID)
                    {
                        subjectsForStudent.Add(subject);
                        break;
                    }
                }
            }

            if (subjectsForStudent.Count > 0)
                studentDAO.AddSubjectsForStudent(subjectsForStudent.ToList(), student.id);
            subjectsForStudent.Clear();
        }

        foreach (Subject subject in subjectDAO.GetAllSubjects())
        {
            foreach (Student student in studentDAO.GetAllStudents())
            {
                foreach (StudentSubject ss in _studentSubject)
                {
                    if (student.id == ss.studentID && subject.id == ss.subjectID)
                    {
                        studentsForSubject.Add(student);
                        break;
                    }
                }
                
            }
            if (studentsForSubject.Count > 0)
                subjectDAO.AddStudentsForSubject(studentsForSubject.ToList(), subject.id);
            studentsForSubject.Clear();
        }

        StudentSubjectObservable.NotifyObservers();

    }

    private int GenerateId()
    {
        if (_studentSubject.Count == 0)
            return 0;
        return _studentSubject[^1].id + 1;
    }

    public void AddStudentSubject(StudentSubject studentSubject)
    {
        studentSubject.id = GenerateId();
        _studentSubject.Add(studentSubject);
        _studentSubjectStorage.Save(_studentSubject);
        StudentSubjectObservable.NotifyObservers();
    }

    public void RemoveStudentSubject(int studentId, int subjectId)
    {
        StudentSubject studentSubject = _studentSubject.Find(ss => ss.studentID == studentId && ss.subjectID == subjectId)!;
        _studentSubject.Remove(studentSubject);
        _studentSubjectStorage.Save(_studentSubject);
        StudentSubjectObservable.NotifyObservers();
    }

    public List<Student>? FindAllStudentsForSubjects(List<Subject> subjects)
    {
        List<Student> students = new List<Student>();
        foreach(Subject subject in subjects)
        {
            Student? s = GetStudentBySubjectId(subject.id);
            if(s != null)
            {
                students.Add(s);
            }
        }
        if (students.Count > 0)
        {
                return students.Distinct().ToList();
        }
        return null;

    }

    public Student? GetStudentBySubjectId(int subjectId)
    {
        StudentSubject? studentSubject = _studentSubject.Find(studentSubject => studentSubject.subjectID == subjectId);
        if(studentSubject != null)
        {
            return _studentDAO.GetStudentById(studentSubject.studentID);
        }
        return null;
    }

    public List<Subject> GetAllSubjectsNotByStudentId(int studentId)
    {
        List<Subject> subjectsForStudent = new List<Subject>();
        List<Subject> allsubjects = _subjectDAO.GetAllSubjects();
        List<Grade> allexamgrade = _grade.FindAll(eg => eg.studentID == studentId);
        List<StudentSubject> listss = _studentSubject.FindAll(ss => ss.studentID == studentId);
        foreach (Subject subject in allsubjects)
        {
            bool inside = false;
            if (listss.Count > 0)
            {

                foreach (StudentSubject studentSubject in listss)
                {
                    if (subject.id == studentSubject.subjectID && studentId == studentSubject.studentID)
                    {
                        inside = true;
                        break;
                    }

                }
            }
            foreach (Grade g in allexamgrade)
            {
                if (subject.id == g.subjectID && studentId == g.studentID)
                {
                    inside = true;
                    break;
                }
            }
            if (!inside)
            {
                subjectsForStudent.Add(subject);
            }
        }


        return subjectsForStudent;
    }

    public void Save()
    {
        _studentSubjectStorage.Save(_studentSubject);
        StudentSubjectObservable.NotifyObservers();
    }

    public void NotifyObservers()
    {
        StudentSubjectObservable.NotifyObservers();
    }
}