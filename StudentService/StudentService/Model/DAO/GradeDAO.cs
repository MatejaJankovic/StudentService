using StudentService.Model;
using StudentService.Storage;
using StudentService.Observer;

namespace StudentService.Model.DAO;

public class GradeDAO
{
    private readonly List<Grade> _grades;
    private readonly Storage<Grade> _storage;

    public SubjectO GradeSubjectO;

    public GradeDAO()
    {
        _storage = new Storage<Grade>("grades.txt");
        _grades = _storage.Load();
        GradeSubjectO = new SubjectO();
    }

    private int GenerateId()
    {
        if (_grades.Count == 0) return 0;
        return _grades[^1].id + 1;
    }

    public Grade AddGrade(Grade grade)
    {
        grade.id = GenerateId();
        _grades.Add(grade);
        _storage.Save(_grades);
        GradeSubjectO.NotifyObservers();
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

        _storage.Save(_grades);
        GradeSubjectO.NotifyObservers();
        return oldGrade;
    }

    public Grade? RemoveGrade(int id)
    {
        Grade? grade = GetGradeById(id);
        if (grade == null) return null;

        _grades.Remove(grade);
        _storage.Save(_grades);
        GradeSubjectO.NotifyObservers();
        return grade;
    }

    private Grade? GetGradeById(int id)
    {
        return _grades.Find(v => v.id == id);
    }

    public List<Grade> GetAllGrades()
    {
        return _grades;
    }
}
