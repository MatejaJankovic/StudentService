using StudentService.Model;
using StudentService.Storage;

namespace StudentService.DAO;

class SubjectDAO
{
    private readonly List<Subject> _subjects;
    private readonly Storage<Subject> _storage;


    public SubjectDAO()
    {
        _storage = new Storage<Subject>("subjects.txt");
        _subjects = _storage.Load();
    }

    private int GenerateId()
    {
        if (_subjects.Count == 0) return 0;
        return _subjects[^1].subjectID + 1;
    }

    public Subject AddSubject(Subject subject)
    {
        subject.subjectID = GenerateId();
        _subjects.Add(subject);
        _storage.Save(_subjects);
        return subject;
    }

    public Subject? UpdateSubject(Subject subject)
    {
        Subject? oldSubject = GetSubjectById(subject.subjectID);
        if (oldSubject is null) return null;

        oldSubject.subjectID = subject.subjectID;
        oldSubject.name = subject.name;
        oldSubject.semester = subject.semester;
        oldSubject.collegeYear = subject.collegeYear;
        oldSubject.subjectProfessor = subject.subjectProfessor;
        oldSubject.numberOfESPB = subject.numberOfESPB;
        oldSubject.studentsWhichPassed = subject.studentsWhichPassed;
        oldSubject.studentsNotPassed = subject.studentsNotPassed;

        _storage.Save(_subjects);
        return oldSubject;
    }

    public Subject? RemoveSubject(int id)
    {
        Subject? subject = GetSubjectById(id);
        if (subject == null) return null;

        _subjects.Remove(subject);
        _storage.Save(_subjects);
        return subject;
    }

    private Subject? GetSubjectById(int id)
    {
        return _subjects.Find(v => v.subjectID == id);
    }

    public List<Subject> GetAllSubjects()
    {
        return _subjects;
    }
}
