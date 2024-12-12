using StudentService.Storage.Serialization;
using System.Text;

namespace StudentService.Model;

public class Department : ISerializable
{
    public int departmentID { get; set; }

    public string departmentName { get; set; }

    public string headOfTheDepartment { get; set; }    

    public List<int> professors { get; set; }

    public Department() { }

    public Department(int departmentID, string departmentName, string headOfTheDepartment, List<int> professors)
    {
        this.departmentID = departmentID;
        this.departmentName = departmentName;
        this.headOfTheDepartment = headOfTheDepartment;
        this.professors = professors;
    }
    public Department(string departmentName, string headOfTheDepartment, List<int> professors)
    {
        this.departmentName = departmentName;
        this.headOfTheDepartment = headOfTheDepartment;
        this.professors = professors;
    }

    public void FromCSV(string[] values)
    {
        departmentID = int.Parse(values[0]);
        departmentName = values[1];
        headOfTheDepartment = values[2];
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            departmentID.ToString(),
            departmentName,
            headOfTheDepartment,
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("DEPARTMENT_ID: " + departmentID + ", ");
        sb.Append("DEPARTMENT_NAME: " + departmentName + ", ");
        sb.Append("HEAD_OF_THE_DEPARTMENT: " + headOfTheDepartment);
        /*sb.Append("PROFESSORS: ");
        foreach (int p in professors)
        {
            sb.Append($"{p.idCardNumber} {p.name} {p.surname}, ");
        }*/
        return sb.ToString();
    }
}
