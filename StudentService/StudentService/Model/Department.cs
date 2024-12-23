using StudentService.Storage.Serialization;
using System.Text;

namespace StudentService.Model;

public class Department : ISerializable
{
    public int id { get; set; } 
    public string departmentCode { get; set; }

    public string departmentName { get; set; }

    public int headOfTheDepartmentID { get; set; }
    public Professor? headOfTheDepartment { get; set; }    

    public List<Professor> professors { get; set; }

    public Department() 
    {
        professors = new List<Professor>(); 
    }

    public Department(string deparmentCode, string departmentName, int headOfTheDepartmentID)
    {
        this.departmentCode = deparmentCode;
        this.departmentName = departmentName;
        this.headOfTheDepartmentID = headOfTheDepartmentID;
        this.professors = new List<Professor>();    
    }

    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        departmentCode = values[1];
        departmentName = values[2];
        headOfTheDepartmentID = int.Parse(values[3]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            departmentCode.ToString(),
            departmentName,
            headOfTheDepartmentID.ToString()
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        if (headOfTheDepartment != null) 
        {
            sb.Append("ID: " + id + ", "); 
            sb.Append("DEPARTMENT_CODE: " + departmentCode + ", ");
            sb.Append("DEPARTMENT_NAME: " + departmentName + ", ");
            sb.Append("HEAD_OF_THE_DEPARTMENT_ID: " + headOfTheDepartmentID + ", ");
            sb.Append("SURNAME: " + headOfTheDepartment.surname + ", ");
            sb.Append("NAME: " + headOfTheDepartment.name);
        }
        else
        {
            sb.Append("ID: " + id + ", ");
            sb.Append("DEPARTMENT_CODE: " + departmentCode + ", ");
            sb.Append("DEPARTMENT_NAME: " + departmentName + ", ");
            sb.Append("HEAD OF THE DEPARTMENT DOESN'T EXIST");
        }
        return sb.ToString();
    }
}
