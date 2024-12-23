using StudentService.Storage.Serialization;
using StudentService.DAO;
using StudentService.Console;
using System.Text;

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
        StringBuilder sb = new StringBuilder();
        if (professorID != -1)
        {
            sb.Append("ID: " + id + ", ");
            sb.Append("SUBJECT_CODE: " + subjectCode + ", ");
            sb.Append("NAME: " + name + ", ");
            sb.Append("SEMESTER: " + semester + ", ");
            sb.Append("COLLEGE_YEAR: " + collegeYear + ", ");
            sb.Append("ESPB: " + ESPB + ", ");
            sb.Append("PROFESSOR_ID: " + professor.id + ", ");
            sb.Append("PROFESSOR_SURNAME: " + professor.surname + ", ");
            sb.Append("PROFESSOR_NAME: " + professor.name);
        }
        else
        {
            sb.Append("ID: " + id + ", ");
            sb.Append("SUBJECT_CODE: " + subjectCode + ", ");
            sb.Append("NAME: " + name + ", ");
            sb.Append("SEMESTER: " + semester + ", ");
            sb.Append("COLLEGE_YEAR: " + collegeYear + ", ");
            sb.Append("ESPB: " + ESPB + ", ");
            sb.Append("PROFESSOR DOESN'T EXIST");
        }
        return sb.ToString();
    }
}