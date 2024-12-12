using StudentService.Model;
using StudentService.Storage;
using StudentService.Observer;

namespace StudentService.DAO;

public class ProfessorDAO
{
    private readonly List<Professor> _professors;
    private readonly Storage<Professor> _storage;
    private SubjectDAO? _subjectDAO;

    public SubjectO ProfessorSubjectO;

    public void SetSubjectDAO(SubjectDAO subjectDAO)
    {
        _subjectDAO = subjectDAO;
    }

    public ProfessorDAO()
    {
        _storage = new Storage<Professor>("professors.txt");
        _professors = _storage.Load();
        ProfessorSubjectO = new SubjectO(); 
    }

    private int GenerateId()
    {
        if (_professors.Count == 0) return 0;
        return _professors[^1].id + 1;
    }

    public Professor AddProfessor(Professor professor)
    {
        professor.id = GenerateId();
        _professors.Add(professor);
        _storage.Save(_professors);
        ProfessorSubjectO.NotifyObservers();
        return professor;
    }

    public Professor? UpdateProfessor(Professor professor)
    {
        Professor? oldProfessor = GetProfessorById(professor.id);
        if (oldProfessor is null) return null;

        oldProfessor.id = professor.id;
        oldProfessor.surname = professor.surname;
        oldProfessor.name = professor.name;
        oldProfessor.address = professor.address;
        oldProfessor.birthDate = professor.birthDate;
        oldProfessor.emailAddress = professor.emailAddress;
        oldProfessor.phoneNumber = professor.phoneNumber;
        oldProfessor.degree = professor.degree;
        oldProfessor.idCardNumber = professor.idCardNumber;
        oldProfessor.yearsOfExperience = professor.yearsOfExperience;
        oldProfessor.subjects = professor.subjects;

        _storage.Save(_professors);
        ProfessorSubjectO.NotifyObservers();
        return oldProfessor;
    }

    public Professor? RemoveProfessor(int id)
    {
        Professor? professor = GetProfessorById(id);
        if (professor == null) return null;

        foreach (int subjectID in professor.subjects)
        {
            if(_subjectDAO == null)
            {
                System.Console.WriteLine("Subject DAO not set but the operation requires it.");
                return null;
            }
            Subject? subject = _subjectDAO.GetSubjectById(subjectID);
            if (subject != null)
            {
                subject.subjectProfessor = -1;
                _subjectDAO.UpdateSubject(subject);
            }
        }

        _professors.Remove(professor);
        _storage.Save(_professors);
        ProfessorSubjectO.NotifyObservers();
        return professor;
    }

    public Professor? GetProfessorById(int id)
    {
        return _professors.Find(v => v.id == id);
    }

    public List<Professor> GetAllProfessors()
    {
        return _professors;
    }
}
