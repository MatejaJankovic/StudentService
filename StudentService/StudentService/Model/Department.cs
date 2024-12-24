using StudentService.Storage.Serialization;
using System.Reflection.Emit;
using System.Text;
using System.Xml.Linq;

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
        if (headOfTheDepartment != null) 
        {
            return $"Id: {id,5} | DepCode: {departmentCode,2} | DepName: {departmentName,2} | Head: {headOfTheDepartment.id} | Surname: {headOfTheDepartment.surname} | Name: {headOfTheDepartment.name}";
        }
        else
        {
            return $"Id: {id,5} | DepCode: {departmentCode,2} | Name: {departmentName,2} | No Head";
        }
    }
}
