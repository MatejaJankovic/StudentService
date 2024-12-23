using StudentService.Storage.Serialization;
using System.Text;
using StudentService.Console;
using StudentService.Storage.Serialization;

namespace StudentService.Model;


public class Grade : ISerializable
{
    public int id { get; set; }
    public Student student { get; set; }
    public int studentID { get; set; }

    public Subject subject { get; set; }
    public int subjectID { get; set; }

    public int grade { get; set; }   
    
    public DateOnly examDate { get; set; }

    public Grade() { }
    public Grade(int studentID, int subjectID, int grade, DateOnly date)
    {
        this.studentID = studentID;
        this.subjectID = subjectID;
        this.grade = grade;
        this.examDate = date;
    }

    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        studentID = int.Parse(values[1]);
        subjectID = int.Parse(values[2]); 
        grade = int.Parse(values[3]);   
        examDate = ConsoleViewUtils.SafeParseDate(values[4]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            student.ToString(),
            subject.ToString(),
            grade.ToString(),
            ConsoleViewUtils.SafePrintDate(examDate),
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("ID: " + id + ", ");
        sb.Append("STUDENT: " + student + ", ");
        sb.Append("SUBJECT: " + subject + ", ");
        sb.Append("GRADE: " + grade + ", ");
        sb.Append("EXAM_DATE: " + examDate);

        return sb.ToString();
    }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        Grade other = (Grade)obj;
        return studentID == other.studentID && subjectID == other.subjectID;
    }
}
