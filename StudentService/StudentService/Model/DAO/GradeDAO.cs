using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;
using System.Xml.Linq;

namespace StudentService.DAO;

public class GradeDAO
{
    private readonly List<Grade> _grades;
    private readonly Storage<Grade> _gradeStorage;

    private StudentDAO _studentDao;
    private SubjectDAO _subjectDao;

    public Observable GradeObservable;

    public GradeDAO(StudentDAO studentDao, SubjectDAO subjectDao)
    {
        _gradeStorage = new Storage<Grade>("grades.txt");
        _grades = _gradeStorage.Load();

        GradeObservable = new Observable();

        _studentDao = studentDao;
        _subjectDao = subjectDao;

        foreach (Student student in _studentDao.GetAllStudents())
        {
            foreach (Subject subject in _subjectDao.GetAllSubjects())
            {
                foreach (Grade eg in _grades)
                {
                    if (subject.id == eg.subjectID && student.id == eg.studentID)
                    {
                        if (!student.grades.Contains(eg))
                        {
                            student.uncompletedSubjects.Remove(subject);
                            student.grades.Add(eg);
                            student.SetAverageGrade();
                            subject.studentsPassed.Add(student);
                            eg.student = student;
                            eg.subject = subject;
                            _studentDao.SaveStudents();
                            _subjectDao.SaveSubjects();
                            GradeObservable.NotifyObservers();
                            break;
                        }
                    }
                }
            }
        }
    }

    private int GenerateId()
    {
        if (_grades.Count == 0)
            return 0;
        return _grades[^1].id + 1;
    }

    public Grade AddGrade(Grade grade)
    {
        grade.id = GenerateId();
        grade.student = _studentDao.GetStudentById(grade.studentID)!;
        grade.subject = _subjectDao.GetSubjectById(grade.subjectID)!;
        _grades.Add(grade);
        _gradeStorage.Save(_grades);
        GradeObservable.NotifyObservers();

        _studentDao.AddGradeForStudent(grade);
        _subjectDao.AddStudentPassedForSubject(grade);
        GradeObservable.NotifyObservers();
        return grade;
    }

    public Grade? UpdateGrade(Grade grade)
    {
        Grade? oldGrade = GetExamByIds(grade.studentID, grade.subjectID);
        if (oldGrade is null)
            return null;
        oldGrade.grade = grade.grade;
        oldGrade.examDate = grade.examDate;

        _gradeStorage.Save(_grades);
        GradeObservable.NotifyObservers();
        return oldGrade;
    }

    public Grade? GetExamByIds(int studId, int subjId)
    {
        return _grades.Find(exam => exam.studentID == studId
                                         && exam.subjectID == subjId);
    }

    public Grade? RemoveGrade(int studId, int subjId)
    {
        Grade? grade = GetExamByIds(studId, subjId);
        if (grade == null) return null;

        _grades.Remove(grade);
        _gradeStorage.Save(_grades);
        GradeObservable.NotifyObservers();

        _studentDao.RemoveGradeForStudent(grade);
        _subjectDao.RemoveStudentPassedForSubject(grade);
        _gradeStorage.Save(_grades);
        GradeObservable.NotifyObservers();
        return grade;
    }

    public List<Grade> GetAllGrades()
    {
        return _grades;
    }

    public void Save()
    {
        _gradeStorage.Save(_grades);
        GradeObservable.NotifyObservers();
    }

    public void NotifyObservers()
    {
        GradeObservable.NotifyObservers();
    }
}