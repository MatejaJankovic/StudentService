using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;

namespace StudentService.Model.DAO;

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

    public bool AssignProfessor(int subjectID, int professorID) {
        // Dodati profesoru ID predmeta u listu, dodati predmetu ID profesora
        // Potrebna provjera da li profesor i predmet postoje, i da li predmet vec ima profesora
        if (_professorDAO == null) {
            System.Console.WriteLine("Professor DAO not set.");
            return false;
        }

        Subject? subject = GetSubjectById(subjectID);
        List<Professor> professors = _professorDAO.GetAllProfessors();
        int oldProfessorID;

        if (subject == null)
        {
            System.Console.WriteLine("Subject not found");
            return false;
        }

        if (professors == null || professors.Count == 0)
        {
            System.Console.WriteLine("No professors exist in the system.");
            return false;
        }

        if (subject.subjectProfessor == professorID)
        {
            System.Console.WriteLine("Subject already assigned to given professor.");
            return true;
        }

    public Subject? UpdateSubject(Subject subject)
    {
        Subject? oldSubject = GetSubjectById(subject.id);
        if (oldSubject is null) return null;

        Professor? newProfessor = _professorDAO.GetProfessorById(professorID);
        if (newProfessor == null) {
            System.Console.WriteLine("No professors with the given ID exist.");
            return false;
        }

        if (subject.subjectProfessor != -1)
        {
            System.Console.WriteLine("Subject already has a professor.");
            oldProfessorID = subject.subjectProfessor;
            Professor? oldProfessor = _professorDAO.GetProfessorById(oldProfessorID);
            if (oldProfessor != null)
            {
                oldProfessor.subjects.Remove(subjectID);
                _professorDAO.UpdateProfessor(oldProfessor);
            }
            subject.subjectProfessor = -1;
            System.Console.WriteLine("Subject successfully removed from old professor.");
        }
        subject.subjectProfessor = professorID;
        Subject? updatedSubject = UpdateSubject(subject);
        if (updatedSubject == null)
        {
            System.Console.WriteLine("Failed to update subject");
            return false;
        }

        
        newProfessor.subjects.Add(subjectID);
        _professorDAO.UpdateProfessor(newProfessor);

        System.Console.WriteLine("Subject assigned successfully.");
        return true;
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

    public void SetSubjectProfessor(int subjectId, Professor professor)
    {
        Subject? subject = GetSubjectById(subjectId);
        subject.professor = professor;
        subject.professorID = professor.id;

        _subjectStorage.Save(_subjects);
        SubjectObservable.NotifyObservers();

    }

        if(subject.subjectProfessor != -1)
        {
            System.Console.WriteLine("Subject had a professor.");
            if (_professorDAO == null)
            {
                System.Console.WriteLine("Professor DAO not initialized.");
                return null;
            }
            else
            {
                int oldProfessorID = subject.subjectProfessor;
                Professor? oldProfessor = _professorDAO.GetProfessorById(oldProfessorID);
                if (oldProfessor != null)
                {
                    oldProfessor.subjects.Remove(id);
                    _professorDAO.UpdateProfessor(oldProfessor);
                }
                else
                {
                    System.Console.WriteLine("Professor with given ID didn't exist.");
                }
            }
            subject.subjectProfessor = -1;
            System.Console.WriteLine("Subject successfully removed from old professor.");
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