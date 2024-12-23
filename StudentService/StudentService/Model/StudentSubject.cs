using StudentService.Storage.Serialization;

namespace StudentService.Model;

public class StudentSubject : ISerializable
{
    public int id { get; set; }
    public int studentID { get; set; }
    public int subjectID { get; set; }
    
    public StudentSubject() {}
    public StudentSubject(int studentID, int subjectID)
    {
        this.studentID = studentID;
        this.subjectID = subjectID;
    }
public string[] ToCSV()
{
    string[] csvValues =
    {
        id.ToString(),
        studentID.ToString(),
        subjectID.ToString()
    };

    return csvValues;
}

    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        studentID = int.Parse(values[1]);
        subjectID = int.Parse(values[2]);
    }
}