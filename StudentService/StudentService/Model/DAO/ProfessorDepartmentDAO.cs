using StudentService.Model;
using StudentService.Observer;
using StudentService.Storage;

namespace StudentService.Model.DAO;

public class ProfessorDepartmentDAO
{
    private readonly List<ProfessorDepartment> _profDep;
    private readonly Storage<ProfessorDepartment> _profDepStorage;

    private ProfessorDAO _professorDAO;
    private DepartmentDAO _departmentDAO;

    public Observable ProfessorDepartmentObservable;

    public ProfessorDepartmentDAO(ProfessorDAO professorDAO, DepartmentDAO departmentDAO)
    {
        _profDepStorage = new Storage<ProfessorDepartment>("professorDepartment.txt");
        _profDep = _profDepStorage.Load();

        _professorDAO = professorDAO;
        _departmentDAO = departmentDAO;

        ProfessorDepartmentObservable = new Observable();

        HashSet<Professor> profsForDep = new HashSet<Professor>();

        foreach (Department department in departmentDAO.GetAllDepartments())
        {
            foreach (Professor professor in professorDAO.GetAllProfessors())
            {
                foreach (ProfessorDepartment pd in _profDep)
                {
                    if (professor.id == pd.professorID && department.id == pd.departmentID)
                    {
                        profsForDep.Add(professor);
                        if (professor.id == department.headOfTheDepartmentID)
                        {
                            department.headOfTheDepartment = professor;
                            department.headOfTheDepartmentID = professor.id;
                            professor.IdOfHeadDepartment = department.id;
                        }
                        break;
                    }
                }
            }
            
            if (profsForDep.Count > 0)
                departmentDAO.AddProfessorsForDep(profsForDep.ToList(), department.id);
            profsForDep.Clear();
        }
    }
    public List<Professor> GetAllProfessorsByDepartmentId(int departmentId)
    {
        List<Professor> professorList = new List<Professor>();
        Department dep = _departmentDAO.GetDepartmentById(departmentId);
        List<ProfessorDepartment> pd = _profDep.FindAll(p => p.departmentID == dep.id);
        if(pd.Count > 0)
        {
            foreach (ProfessorDepartment pdepartment in pd)
            {
                Professor prof = _professorDAO.GetProfessorById(pdepartment.professorID);
                professorList.Add(prof);
            }
        }

        return professorList;
    }
    
    public void Save()
    {
        _profDepStorage.Save(_profDep);
        ProfessorDepartmentObservable.NotifyObservers();
    }

}