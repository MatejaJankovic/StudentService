using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;
using System.Xml.Linq;

namespace StudentService.DAO;

public class SubjectDAO
{
    private List<Subject> _subjects;
    private readonly Storage<Subject> _subjectStorage;

    public Observable SubjectObservable;

    public SubjectDAO()
    {
        _subjectStorage = new Storage<Subject>("subjects.txt");
        _subjects = _subjectStorage.Load();
        SubjectObservable = new Observable();
    }
    private int GenerateSubjectId()
    {
        if (_subjects.Count == 0)
            return 0;
        return _subjects.Max(s => s.id) + 1;
    }
    public Subject AddSubject(Subject subject)
    {
        subject.id = GenerateSubjectId();
        _subjects.Add(subject);
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();

        return subject;
    }

    public void AddStudentPassedForSubject(Grade grade)
    {
        Subject subject = _subjects.Find(s => s.id == grade.subjectID)!;
        subject.studentsPassed.Add(grade.student);
        subject.studentsNotPassed.Remove(grade.student);
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
    }

    public void RemoveStudentPassedForSubject(Grade grade)
    {
        Subject subject = _subjects.Find(s => s.id == grade.subjectID)!;
        subject.studentsPassed.Remove(grade.student);
        subject.studentsNotPassed.Add(grade.student);
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
    }

    public void RemoveStudentNotPassed(Student student, int subjectid)
    {
        Subject subject = _subjects.Find(s => s.id == subjectid)!;
        subject.studentsNotPassed.Remove(student);
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
    }

    public Subject GetSubjectAddStudent(Student student)
    {
        Subject subject = _subjects.First();
        subject.studentsNotPassed.Add(student);
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
        return subject;
    }

    public Subject? UpdateSubject(Subject subject)
    {
        Subject? oldSubject = GetSubjectById(subject.id);
        if (oldSubject is null) return null;

        oldSubject.subjectCode = subject.subjectCode;
        oldSubject.name = subject.name;
        oldSubject.professorID = subject.professorID;
        oldSubject.semester = subject.semester;
        oldSubject.collegeYear = subject.collegeYear;
        oldSubject.ESPB = subject.ESPB;
        oldSubject.professor = subject.professor;

        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
        return oldSubject;
    }

    public Subject? RemoveSubject(int id)
    {
        Subject? subject = GetSubjectById(id);
        if (subject == null)
            return null;

        if (subject.studentsNotPassed.Count != 0 || subject.studentsPassed.Count != 0 || subject.professorID != -1)
        {
            System.Console.WriteLine("Cannot remove subject that has students!\nRemove them first and then you can remove subject.");
            Subject subj = new Subject();
            subj.id = -1;
            return subj;
        }

        _subjects.Remove(subject);
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
        return subject;
    }

    public void AddStudentsForSubject(List<Student> students, int id)
    {
        _subjects.Find(subject => subject.id == id)!.studentsNotPassed = students;
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
    }

    public void AddStudentForSubject(Student student, int subjectid)
    {
        _subjects.Find(subject => subject.id == subjectid)!.studentsNotPassed.Add(student);
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
    }

    public void SaveSubjects()
    {
        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
    }

    public Subject? GetSubjectById(int id)
    {
        return _subjects.Find(s => s.id == id);
    }

    public List<Subject> GetAllSubjects()
    {
        return _subjects;
    }
    public void NotifyObservers()
    {
        SubjectObservable.NotifyObservers();
    }

    public List<Subject>? FindSubjectsByText(string text)
    {
        string[] inputs = text.Split(',');
        if (inputs.Length == 1)
        {
            string subjectName = inputs[0];
            return _subjects.FindAll(subject => subject.name == subjectName);
        }
        else if (inputs.Length == 2)
        {
            string subjectName = inputs[0];
            string subjectCode = inputs[1].Trim();
            return _subjects.FindAll(subject => subject.name == subjectName && subject.subjectCode == subjectCode);
        }

        return null;
    }

    public void SetSubjectProfessor(int subjectid, Professor professor)
    {
        Subject? subject = GetSubjectById(subjectid);
        subject.professor = professor;
        subject.professorID = professor.id;

        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();

    }

    public List<Subject>? FindSubjectsByProfessorid(int professorid)
    {
        return _subjects.FindAll(subject => subject.professorID == professorid);
    }

    public void SortSubjects(string columnName, int sortDirection)
    {
        switch (columnName)
        {
            case "SubjectCode":
                _subjects = _subjects.OrderBy(s => s.subjectCode).ToList();
                break;
            case "Name":
                _subjects = _subjects.OrderBy(s => s.name).ToList();
                break;
            case "Espb":
                _subjects = _subjects.OrderBy(s => s.ESPB).ThenBy(s => s.name).ToList();
                break;
            case "YearOfStudy":
                _subjects = _subjects.OrderBy(s => s.collegeYear).ThenBy(s => s.name).ToList();
                break;
            case "Semester":
                _subjects = _subjects.OrderBy(s => s.semester).ThenBy(s => s.name).ToList();
                break;
        }

        if (sortDirection == 1)
        {
            _subjects.Reverse();
        }

        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();
    }

    public List<Subject> GetSortedSearchedSubjects(List<int> ids)
    {
        List<Subject> retVal = new List<Subject>();
        foreach (int id in ids)
        {
            Subject? subject = _subjects.Find(s => s.id == id);
            if (subject != null)
            {
                retVal.Add(subject);
            }
        }

        return retVal;
    }
}