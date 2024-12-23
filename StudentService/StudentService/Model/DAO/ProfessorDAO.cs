using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;

namespace StudentService.Model.DAO;

public class ProfessorDAO
{
    private List<Professor> _professors;
    private readonly Storage<Professor> _professorStorage;

    private readonly List<ProfessorDepartment> _professorDepartments;
    private readonly Storage<ProfessorDepartment> _professorDepartmentStorage;

    public Observable ProfessorObservable;

    public ProfessorDAO()
    {
        _professorStorage = new Storage<Professor>("professors.txt");
        _professors = _professorStorage.Load();

        _professorDepartmentStorage = new Storage<ProfessorDepartment>("professorDepartment.txt");
        _professorDepartments = _professorDepartmentStorage.Load();
        ProfessorObservable = new Observable();
    }

    private int GenerateProfessorId()
    {
        if (_professors.Count == 0)
            return 0;
        return _professors.Max(p => p.id) + 1;
    }
    public Professor AddProfessor(Professor professor)
    {
        professor.id = GenerateProfessorId();
        _professors.Add(professor);
        _professorStorage.Save(_professors);
        ProfessorObservable.NotifyObservers();
        
        return professor;
    }

    public Professor? UpdateProfessor(Professor professor)
    {
        Professor? oldProfessor = GetProfessorById(professor.id);
        if (oldProfessor is null)
            return null;

        oldProfessor.surname = professor.surname;
        oldProfessor.name = professor.name;
        oldProfessor.birthDate = professor.birthDate;
        oldProfessor.address = professor.address;
        oldProfessor.phoneNumber = professor.phoneNumber;
        oldProfessor.emailAddress = professor.emailAddress;
        oldProfessor.idCardNumber = professor.idCardNumber;
        oldProfessor.degree = professor.degree;
        oldProfessor.yearsOfExperience = professor.yearsOfExperience;
        oldProfessor.IdOfHeadDepartment = professor.IdOfHeadDepartment;

        _professorStorage.Save(_professors);
        ProfessorObservable.NotifyObservers();
        return oldProfessor;
    }

    public Professor? GetProfessorById(int id)
    {
        return _professors.Find(p => p.id == id);
    }

    public Professor? RemoveProfessor(int id)
    {
        Professor? professor = GetProfessorById(id);
        if (professor == null) return null;

        if (professor.subjects.Count != 0 || professor.IdOfHeadDepartment != -1)
        {
            System.Console.WriteLine("Cannot remove professor that has subject/s or is head of the department!");
            Professor prof = new Professor();
            prof.id = -1;
            return prof;
        }

        List<ProfessorDepartment> listpd = _professorDepartments.FindAll(p => p.professorID == id);
        if (listpd.Count > 0)
        {
            foreach (ProfessorDepartment pd in listpd)
            {
                _professorDepartments.Remove(pd);
            }
            _professorDepartmentStorage.Save(_professorDepartments);
        }

        _professors.Remove(professor);
        _professorStorage.Save(_professors);
        ProfessorObservable.NotifyObservers();
        return professor;
    }

    public void AddSubjectsForProfessor(List<Subject> subjects, int Id)
    {
        _professors.Find(professor => professor.id == Id)!.subjects = subjects;
        _professorStorage.Save(_professors);
    }

    public List<Professor> GetAllProfessors()
    {
        return _professors;
    }
    public void SaveProfessors()
    {
        _professorStorage.Save(_professors);
        ProfessorObservable.NotifyObservers();
    }

    public void NotifyObservers()
    {
        ProfessorObservable.NotifyObservers();
    }

    public List<Professor>? FindProfessorsByText(string text)
    {
        string[] inputs = text.Split(',');
        if (inputs.Length == 1)
        {
            string lastname = inputs[0];
            return _professors.FindAll(professor => professor.surname == lastname);
        }
        else if (inputs.Length == 2)
        {
            string lastname = inputs[0];
            string name = inputs[1].Trim();
            return _professors.FindAll(professor => professor.surname == lastname && professor.name == name);
        }

        return null;
    }
    
    public Professor? FindProfessorById(int professorId)
    {
        return _professors.Find(p => p.id == professorId);
    }

    public bool CanProfessorBeAChief(int professorId)
    {
        Professor professor = GetProfessorById(professorId);
        if(string.Equals(professor.degree, "vanredni profesor", StringComparison.OrdinalIgnoreCase) || string.Equals(professor.degree, "redovni profesor", StringComparison.OrdinalIgnoreCase))
        {
            if(professor.yearsOfExperience >= 5)
            {
                return true;
            }
            return false;
        }
        else
        {
            return false;
        }
    }

    public void SortProfessors(string columnName, int sortDirection)
    {
        switch (columnName)
        {
            case "Name":
                _professors = _professors.OrderBy(p => p.name).ThenBy(p=>p.surname).ToList();
                break;
            case "Surname":
                _professors = _professors.OrderBy(p => p.surname).ThenBy(p => p.name).ToList();
                break;
            case "Degree":
                _professors = _professors.OrderBy(p => p.degree).ThenBy(p => p.name).ToList();
                break;
            case "E-mail":
                _professors = _professors.OrderBy(p => p.emailAddress).ToList();
                break;
        }
        
        if (sortDirection == 1)
        {
            _professors.Reverse();
        }

        _professorStorage.Save(_professors);
        ProfessorObservable.NotifyObservers();
    }

    public List<Professor> GetSortedSearchedProfessors(List<int> ids)
    {
        List<Professor> retVal = new List<Professor>();
        foreach (int id in ids)
        {
            Professor? professor = _professors.Find(p => p.id == id);
            if (professor != null)
            {
                retVal.Add(professor);
            }
        }

        return retVal;
    }
}