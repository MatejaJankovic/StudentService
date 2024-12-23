using StudentService.Console;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;

namespace StudentService.DAO;

public class GradeDAO
{
    private readonly List<Grade> _grades;
    private readonly Storage<Grade> _gradeStorage;

    private StudentDAO _studentDAO;
    private SubjectDAO _subjectDAO;

    public Observable GradeObservable;

    public GradeDAO(StudentDAO studentDAO, SubjectDAO subjectDAO)
    {
        _gradeStorage = new Storage<Grade>("Grades.txt");
        _grades = _gradeStorage.Load();

        GradeObservable = new Observable();

        _studentDAO = studentDAO;
        _subjectDAO = subjectDAO;

        foreach (Student student in _studentDAO.GetAllStudents())
        {
            foreach (Subject subject in _subjectDAO.GetAllSubjects())
            {
                foreach (Grade grade in _grades)
                {
                    if (subject.id == grade.subjectID && student.id == grade.studentID)
                    {
                        if (!student.grades.Contains(grade))
                        {
                            student.uncompletedSubjects.Remove(subject);
                            student.grades.Add(g);
                            student.SetAverageGrade();
                            subject.studentsPassed.Add(student);
                            g.Student = student;
                            g.Subject = subject;
                            _studentDAO.SaveStudents();
                            _subjectDAO.SaveSubjects();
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
        grade.student = _studentDAO.GetStudentById(grade.studentID)!;
        grade.subject = _subjectDAO.GetSubjectById(grade.subjectID)!;
        _grades.Add(grade);
        _gradeStorage.Save(_grades);
        GradeObservable.NotifyObservers();

        _studentDAO.AddGradeForStudent(grade);
        _subjectDAO.AddStudentPassedForSubject(grade);
        GradeObservable.NotifyObservers();
        return grade;
    }

    public Grade? UpdateGrade(Grade grade)
    {
        Grade? oldGrade = GetGradeById(grade.id);
        if (oldGrade is null) return null;

        oldGrade.id = grade.id;
        oldGrade.student = grade.student;   
        oldGrade.subject = grade.subject;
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

        _studentDAO.RemoveGradeForStudent(grade);
        _subjectDAO.RemoveStudentPassedForSubject(grade);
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