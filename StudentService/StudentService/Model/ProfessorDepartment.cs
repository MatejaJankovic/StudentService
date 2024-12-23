using StudentService.Storage.Serialization;

namespace StudentService.Model;

public class ProfessorDepartment : ISerializable
{
    public int id { get; set; }
    public int professorID { get; set; }
    public int departmentID { get; set; }

    public ProfessorDepartment() {}
    
    public ProfessorDepartment(int professorID, int departmentID)
    {
        this.professorID = professorID;
        this.departmentID = departmentID;
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            professorID.ToString(),
            departmentID.ToString()
        };

        return csvValues;
    }

    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        professorID = int.Parse(values[1]);
        departmentID = int.Parse(values[2]);
    }
}