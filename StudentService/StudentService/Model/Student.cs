using StudentService.Storage.Serialization;
using System.Globalization;
using System.Text;
using StudentService.Controller;

namespace StudentService.Model;

public enum FinancingStatus {B,S}
public class Student : ISerializable
{
    public int id { get; set; }

    public string surname { get; set; }    

    public string name { get; set; }

    public string address { get; set; }  

    public DateOnly birthDate { get; set; }

    public string emailAddress { get; set; }

    public string phoneNumber { get; set; }

    public string indexNumber { get; set; }

    public int yearOfStudy { get; set; }

    public FinancingStatus status { get; set; }

    public float averageGrade { get; set; }

    public List<int> completedSubjectsGrades { get; set; }

    public List<Subject> uncompletedSubjects { get; set; }

    public Student()
    {
    }

    public Student(int id, string surname, string name, string address, DateOnly birthDate, string emailAddress, string phoneNumber, string indexNumber, int yearOfStudy, FinancingStatus status, float averageGrade, List<int> completedSubjectsGrades, List<Subject> uncompletedSubjects)
    {
        this.id = id;
        this.surname = surname;
        this.name = name;
        this.address = address;
        this.birthDate = birthDate;
        this.emailAddress = emailAddress;
        this.phoneNumber = phoneNumber;
        this.indexNumber = indexNumber;
        this.yearOfStudy = yearOfStudy;
        this.status = status;
        this.averageGrade = averageGrade;
        this.completedSubjectsGrades = completedSubjectsGrades;
        this.uncompletedSubjects = uncompletedSubjects;
    }
    public Student(string surname, string name, string address, DateOnly birthDate, string emailAddress, string phoneNumber, string indexNumber, int yearOfStudy, FinancingStatus status, float averageGrade, List<int> completedSubjectsGrades, List<Subject> uncompletedSubjects)
    {
        this.surname = surname;
        this.name = name;
        this.address = address;
        this.birthDate = birthDate;
        this.emailAddress = emailAddress;
        this.phoneNumber = phoneNumber;
        this.indexNumber = indexNumber;
        this.yearOfStudy = yearOfStudy;
        this.status = status;
        this.averageGrade = averageGrade;
        this.completedSubjectsGrades = completedSubjectsGrades;
        this.uncompletedSubjects = uncompletedSubjects;
    }
    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        surname = values[1];
        name = values[2];
        address = values[3];
        //birthDate = DateTime.ParseExact(values[4], "d/M/yyyy", CultureInfo.InvariantCulture);
        birthDate = ConsoleViewUtils.SafeParseDate(values[4]);
        emailAddress = values[5];
        phoneNumber = values[6];
        indexNumber = values[7];
        yearOfStudy = int.Parse(values[8]);
        Enum.TryParse(values[9], out FinancingStatus status);
        averageGrade = float.Parse(values[10]);
        //CompletedSubjectsGrades = completedSubjectsGrades;
        //UncompletedSubjects = uncompletedSubjects;
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            surname,
            name,
            address,
            //birthDate.ToString(),
            ConsoleViewUtils.SafePrintDate(birthDate),
            emailAddress,
            phoneNumber,
            indexNumber,
            yearOfStudy.ToString(),
            status.ToString(),
            averageGrade.ToString(),
            //CompletedSubjectsGrades = completedSubjectsGrades;
            //UncompletedSubjects = uncompletedSubjects;
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("ID: " + id + ", ");
        sb.Append("SURNAME: " + surname + ", ");
        sb.Append("NAME: " + name + ", ");
        sb.Append("ADDRESS: " + address + ", ");
        sb.Append("BIRTH_DATE: " + birthDate + ", ");
        sb.Append("EMAIL_ADDRESS: " + emailAddress + ", ");
        sb.Append("PHONE_NUMBER: " + phoneNumber + ", ");
        sb.Append("INDEX_NUMBER: " + indexNumber + ", ");
        sb.Append("YEAR_OF_STUDY: " + yearOfStudy + ", ");
        sb.Append("STATUS: " + status + ", ");
        sb.Append("AVERAGE_GRADE: " + averageGrade + ", ");
        sb.Append("COMPLETED_SUBJECTS_GRADES: ");
        foreach (int grade in completedSubjectsGrades)
        {
             sb.Append($"{grade}, ");
        }
        sb.Append("UNCOMPLETED_SUBJECTS: ");
        foreach (Subject s in uncompletedSubjects)
        {
            sb.Append($"{s.name}, ");
        }
        return sb.ToString();
    }
}
