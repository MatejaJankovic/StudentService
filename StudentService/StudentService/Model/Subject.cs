using StudentService.Storage.Serialization;
using StudentService.DAO;
using StudentService.Console;
using System.Text;
using System.Xml.Linq;

namespace StudentService.Model;

public enum Semester { SUMMER, WINTER }
public class Subject : ISerializable
{
    public int id { get; set; }
    public string subjectCode { get; set; }

    public string name { get; set; }

    public Semester semester { get; set; }

    public int collegeYear { get; set; }

    public Professor professor { get; set; }
    public int professorID { get; set; }
    public int ESPB { get; set; }
    public List<Student> studentsPassed { get; set; }
    public List<Student> studentsNotPassed { get; set; }

    public Subject() 
    {
        professorID = -1;
        studentsPassed = new List<Student>();
        studentsNotPassed = new List<Student>();
    }
    public Subject(string subjectCode, string name, Semester semester, int year, int espb, int professorID)
    {
        this.subjectCode = subjectCode;
        this.name = name;
        this.professorID = professorID;
        this.semester = semester;
        this.collegeYear = year;
        this.ESPB = espb;
        this.studentsPassed = new List<Student>();
        this.studentsNotPassed = new List<Student>();
    }

    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        subjectCode = values[1];
        name = values[2];
        semester = (Semester)Enum.Parse(typeof(Semester), values[3]);        //Enum.TryParse(values[3], out Semester semester);
        collegeYear = int.Parse(values[4]);
        ESPB = int.Parse(values[5]);
        professorID = int.Parse(values[6]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            subjectCode.ToString(),
            name,
            semester.ToString(),
            collegeYear.ToString(),
            ESPB.ToString(),
            professorID.ToString(),
        };
        return csvValues;
    }

    public override string ToString()
    {
        if (professorID != -1)
        {
            return $"Id: {id,5} | SubjectCode: {subjectCode,2} | Name: {name,3} | Semester: {semester,3} | CollegeYear {collegeYear,3} | ESPB: {ESPB,3} | ProfessorID: {professor.id,3} | Surname: {professor.surname} | Name: {professor.name}";
        }
        else
        {
            return $"Id: {id,5} | SubjectCode: {subjectCode,2} | Name: {name,3} | Semester: {semester,3} | CollegeYear {collegeYear,3} | ESPB: {ESPB,3} | No Professor";
        }
    }
}