using StudentService.Storage.Serialization;
using System.Text;

namespace StudentService.Model;

public enum Semester { SUMMER, WINTER }
public class Subject : ISerializable
{
    public int subjectID { get; set; }

    public string name { get; set; }

    public Semester semester { get; set; }

    public int collegeYear { get; set; }

    public int subjectProfessor { get; set; }

    public int numberOfESPB { get; set; }

    public List<Student> studentsWhichPassed { get; set; }

    public List<Student> studentsNotPassed{ get; set; }


    public Subject() { }
    public Subject(int subjectID, string name, Semester semester, int collegeYear, int subjectProfessor, int numberOfESPB, List<Student> studentsWhichPassed, List<Student> studentsNotPassed)
    {
        this.subjectID = subjectID;
        this.name = name;
        this.semester = semester;
        this.collegeYear = collegeYear;
        this.subjectProfessor = subjectProfessor;
        this.numberOfESPB = numberOfESPB;
        this.studentsWhichPassed = studentsWhichPassed;
        this.studentsNotPassed = studentsNotPassed;
    }
    public Subject(string name, Semester semester, int collegeYear, int subjectProfessor, int numberOfESPB, List<Student> studentsWhichPassed, List<Student> studentsNotPassed)
    {
        this.name = name;
        this.semester = semester;
        this.collegeYear = collegeYear;
        this.subjectProfessor = subjectProfessor;
        this.numberOfESPB = numberOfESPB;
        this.studentsWhichPassed = studentsWhichPassed;
        this.studentsNotPassed = studentsNotPassed;
    }

    public void FromCSV(string[] values)
    {
        subjectID = int.Parse(values[0]);
        name = values[1];
        Enum.TryParse(values[2], out Semester semester);
        collegeYear = int.Parse(values[3]);
        subjectProfessor = int.Parse(values[4]);
        numberOfESPB = int.Parse(values[5]);
        //studentsWhichPassed.FromCSV(values[6]);
        //studentsNotPassed.FromCSV(values[7]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            subjectID.ToString(),
            name,
            semester.ToString(),
            collegeYear.ToString(),
            subjectProfessor.ToString(),
            numberOfESPB.ToString(),
            //studentsWhichPassed.ToString(),
            //studentsNotPassed.ToString()
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("SUBJECT_ID: " + subjectID + ", ");
        sb.Append("NAME: " + name + ", ");
        sb.Append("SEMESTER: " + semester + ", ");
        sb.Append("COLLEGE_YEAR: " + collegeYear + ", ");
        sb.Append("SUBJECT_PROFESSOR: " + subjectProfessor + ", ");
        sb.Append("NUMBER_OF_ESPB: " + numberOfESPB + ", ");
        sb.Append("STUDENTS_WHICH_PASSED: ");
        foreach (Student s in studentsWhichPassed)
        {
            sb.Append($"{s.name} {s.surname}, ");
        }
        sb.Append("STUDENTS_NOT_PASSED: ");
        foreach (Student s in studentsNotPassed)
        {
            sb.Append($"{s.name} {s.surname}, ");
        }
        return sb.ToString();
    }
}