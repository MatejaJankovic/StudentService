using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;

namespace StudentService.DAO;

public class SubjectDAO
{
    private readonly List<Subject> _subjects;
    private readonly Storage<Subject> _storage;
    private ProfessorDAO? _professorDAO;

    public SubjectO SubjectSubjectO;

    public bool SetProfessorDAO(ProfessorDAO professorDAO)
    {
        _professorDAO = professorDAO;
        if (professorDAO == null)
            return false;

        return true;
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

        /*bool professorExists = professors.Any(p => p.id == professorID);
        if (!professorExists)
        {
            System.Console.WriteLine("No professors with the given ID exist.");
            return;
        }*/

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

    public SubjectDAO()
    {
        _storage = new Storage<Subject>("subjects.txt");
        _subjects = _storage.Load();
        SubjectSubjectO = new SubjectO();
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
        SubjectSubjectO.NotifyObservers();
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
        SubjectSubjectO.NotifyObservers();
        return oldSubject;
    }

    public Subject? RemoveSubject(int id)
    {
        Subject? subject = GetSubjectById(id);

        if (subject == null) return null;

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

        _subjects.Remove(subject);
        _storage.Save(_subjects);
        SubjectSubjectO.NotifyObservers();
        return subject;
    }

    public Subject? GetSubjectById(int id)
    {
        return _subjects.Find(v => v.subjectID == id);
    }

    public List<Subject> GetAllSubjects()
    {
        return _subjects;
    }
}
