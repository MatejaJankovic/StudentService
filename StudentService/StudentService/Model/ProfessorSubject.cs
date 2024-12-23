using StudentService.Storage.Serialization;

namespace StudentService.DAO;

public class ProfessorSubject : ISerializable
{
    public int id { get; set; }
    public int professorID { get; set; }
    public int subjectID { get; set; }
    
    public ProfessorSubject() {}
    public ProfessorSubject(int professorID, int subjectID)
    {
        this.professorID = professorID;
        this.subjectID = subjectID;
    }
    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            professorID.ToString(),
            subjectID.ToString()
        };

        return csvValues;
    }

    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        professorID = int.Parse(values[1]);
        subjectID = int.Parse(values[2]);
    }
}