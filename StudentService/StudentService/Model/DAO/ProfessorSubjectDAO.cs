using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;

namespace StudentService.Model.DAO;

public class ProfessorSubjectDAO
{
    private readonly List<ProfessorSubject> _professorSubject;
    private readonly List<Subject> _subject;
    private readonly Storage<ProfessorSubject> _professorSubjectStorage;
    private readonly Storage<Subject> _subjectStorage;

    private ProfessorDAO _professorDAO;
    private SubjectDAO _subjectDAO;

    public Observable ProfessorSubjectObservable;
    public ProfessorSubjectDAO(ProfessorDAO professorDao, SubjectDAO subjectDao)
    {
        _professorSubjectStorage = new Storage<ProfessorSubject>("professorSubject.txt");
        _professorSubject = _professorSubjectStorage.Load();

        _subjectStorage = new Storage<Subject>("subjects.txt");
        _subject = _subjectStorage.Load();

        ProfessorSubjectObservable = new Observable();

        _professorDAO = professorDao;
        _subjectDAO = subjectDao;

        HashSet<Subject> subjectsForProfessor = new HashSet<Subject>();

        foreach (Professor professor in professorDao.GetAllProfessors())
        {
            foreach (Subject subject in subjectDao.GetAllSubjects())
            {
                foreach (ProfessorSubject ps in _professorSubject)
                {
                    if (subject.id == ps.subjectID && professor.id == ps.professorID)
                    {
                        subjectsForProfessor.Add(subject);
                        subject.professorID = professor.id;
                        subject.professor = professor;
                        break;
                    }
                }
            }

            if (subjectsForProfessor.Count > 0)
                professorDao.AddSubjectsForProfessor(subjectsForProfessor.ToList(), professor.id);
            subjectsForProfessor.Clear();
        }
    }

    public List<Professor>? FindAllProfessorsForSubjects(List<Subject> unsubmittedSubjects)
    {
        List<Professor> professors = new List<Professor>();
        foreach (Subject subject in unsubmittedSubjects)
        {
            Professor p = GetProfessorBySubjectId(subject.id);
            if (p != null)
                professors.Add(p);
        }

        if (professors.Count > 0)
            return professors.Distinct().ToList();
        return null;
    }

    public Professor? GetProfessorBySubjectId(int subjectId)
    {
        ProfessorSubject? ps = _professorSubject.Find(ps => ps.subjectID == subjectId);
        if (ps != null)
            return _professorDAO.FindProfessorById(ps.professorID);
        return null;
    }

    private int GenerateProfessorSubjectId()
    {
        if (_professorSubject.Count == 0)
            return 0;
        return _professorSubject[^1].id + 1;
    }

    public void SetProfessorSubject(int professorId, int subjectId)
    {
        if(professorId != -1){
            ProfessorSubject ps = new ProfessorSubject(professorId, subjectId);
            ps.id = GenerateProfessorSubjectId();
            _professorSubject.Add(ps);
            _professorSubjectStorage.Save(_professorSubject);
        }
    }
    public void SetProfessorForSubject(int subjectId, Professor professor)
    {
        Subject? subject = _subjectDAO.GetSubjectById(subjectId);
        subject.professor = professor;
        subject.professorID = professor.id;
        professor.subjects.Add(subject);
        ProfessorSubject? ps = _professorSubject.Find(ps => ps.subjectID == subjectId);
        if (ps != null)
        {
            ps.professorID = subject.professorID;

        }
        else
        {
            ProfessorSubject profs = new ProfessorSubject(subject.professorID, subjectId);
            profs.id = GenerateProfessorSubjectId();
            _professorSubject.Add(profs);
        }

        _professorSubjectStorage.Save(_professorSubject);
    }

    public bool RemoveProfessorFromSubject(int subjectId)
    {
        Subject? subject = _subjectDAO.GetSubjectById(subjectId);
        Professor? professor = _professorDAO.GetProfessorById(subject.professorID);
        if (professor != null && subject != null)
        {
            ProfessorSubject? ps = _professorSubject.Find(ps => ps.subjectID == subjectId && ps.professorID == subject.professorID);

            subject.professor = null;
            subject.professorID = -1;

            professor.subjects.Remove(subject);

            _professorSubject.Remove(ps);

            _professorSubjectStorage.Save(_professorSubject);
            _subjectDAO.UpdateSubject(subject);
            return true;
        }
        else
            return false;

    }

    public List<Subject> GetAllSubjectsByProfessorId(int professorId)
    {
        List<Subject> subjectsForProfessor = new List<Subject>();

        List<ProfessorSubject> allps = _professorSubject.FindAll(ps => ps.professorID == professorId);
        if (allps.Count > 0)
        {
            foreach (ProfessorSubject ps in allps)
            {
                Subject? s = _subjectDAO.GetSubjectById(ps.subjectID);
                subjectsForProfessor.Add(s);
            }
        }

        return subjectsForProfessor;
    }

    public List<Subject> GetAllSubjectsNotByProfessorId(int professorId)
    {
        List<Subject> subjectsForProfessor = _subject.FindAll(s => s.professorID == -1);
        return subjectsForProfessor;
    }

    public void Save()
    {
        _professorSubjectStorage.Save(_professorSubject);
        ProfessorSubjectObservable.NotifyObservers();
    }

    public void NotifyObservers()
    {
        ProfessorSubjectObservable.NotifyObservers();
    }

}