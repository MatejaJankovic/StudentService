using StudentService.Storage.Serialization;
using System.Text;
using StudentService.Controller;

namespace StudentService.Model;


public class Grade : ISerializable
{
    public int id { get; set; }
    public int student { get; set; }

    public int subject { get; set; }

    public int grade { get; set; }   
    
    public DateOnly examDate { get; set; }

    public Grade() { }
    public Grade(int id, int student, int subject, int grade, DateOnly examDate)
    {
        this.id = id;
        this.student = student;
        this.subject = subject;
        this.grade = grade;
        this.examDate = examDate;
    }
    public Grade(int student, int subject, int grade, DateOnly examDate)
    {
        this.student = student;
        this.subject = subject;
        this.grade = grade;
        this.examDate = examDate;
    }

    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        student = int.Parse(values[1]);
        subject = int.Parse(values[2]); 
        grade = int.Parse(values[3]);   
        //examDate = DateOnly.Parse(values[4]);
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
            //examDate.ToString()
            ConsoleViewUtils.SafePrintDate(examDate),
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("STUDENT: " + student + ", ");
        sb.Append("SUBJECT: " + subject + ", ");
        sb.Append("GRADE: " + grade + ", ");
        sb.Append("EXAM_DATE: " + examDate);

        return sb.ToString();
    }
}
