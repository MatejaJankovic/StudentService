using System.Text;
using StudentService.Storage.Serialization;
using StudentService.Console;

namespace StudentService.Model;

public enum FinancingStatus {B,S}
public class Student : ISerializable
{
    public int id { get; set; }

    public string surname { get; set; }    

    public string name { get; set; }

    public Address address { get; set; }  

    public DateOnly birthDate { get; set; }

    public string emailAddress { get; set; }

    public string phoneNumber { get; set; }

    public Index index { get; set; }

    public int yearOfStudy { get; set; }

    public FinancingStatus status { get; set; }

    public float averageGrade { get; set; }

    public List<Grade> grades { get; set; }

    public List<Subject> uncompletedSubjects { get; set; }


    public Student()
    {
        grades = new List<Grade>();
        uncompletedSubjects = new List<Subject>();
        address = new Address();
        index = new Index();
    }

    public Student(string surname, string name, DateOnly birthDate, string street, int streetNumber, string place, string country, string phoneNumber, string emailAddress, string studyProgramme, int enrollmentNumber, int enrollmentYear, int year, FinancingStatus status)
    {
        this.surname = surname;
        this.name = name;
        this.birthDate = birthDate;
        address = new Address(street, streetNumber, place, country);
        index = new Index(studyProgramme, enrollmentNumber, enrollmentYear);
        this.phoneNumber = phoneNumber;
        this.emailAddress = emailAddress;
        this.yearOfStudy = year;
        this.status = status;
        grades = new List<Grade>();
        uncompletedSubjects = new List<Subject>();
    }

    public void SetAverageGrade()
    {
        averageGrade = 0;
        if (grades.Count != 0)
        {
            foreach (Grade examGrade in grades)
            {
                averageGrade += examGrade.grade;
            }

            averageGrade /= grades.Count;
        }
    }
    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        surname = values[1];
        name = values[2];
        birthDate = ConsoleViewUtils.SafeParseDate(values[3]);
        phoneNumber = values[4];
        emailAddress = values[5];
        yearOfStudy = int.Parse(values[6]);
        status = (FinancingStatus)Enum.Parse(typeof(FinancingStatus), values[7]);     //Enum.TryParse(values[7], out FinancingStatus status);
        averageGrade = float.Parse(values[8]);
        address.street = values[9];
        address.streetNumber = int.Parse(values[10]);
        address.place = values[11];
        address.country = values[12];
        index.studyProgrammeDesignation = values[13];
        index.enrollmentNumber = int.Parse(values[14]);
        index.enrollmentYear = int.Parse(values[15]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            surname,
            name,
            ConsoleViewUtils.SafePrintDate(birthDate),
            phoneNumber,
            emailAddress,
            yearOfStudy.ToString(),
            status.ToString(),
            String.Format("{0:0.00}", averageGrade),
            address.street,
            address.streetNumber.ToString(),
            address.place,
            address.country,
            index.studyProgrammeDesignation,
            index.enrollmentNumber.ToString(),
            index.enrollmentYear.ToString()
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("ID: " + id + ", ");
        sb.Append("SURNAME: " + surname + ", ");
        sb.Append("NAME: " + name + ", ");
        sb.Append("BIRTH_DATE: " + birthDate + ", ");
        sb.Append("PHONE_NUMBER: " + phoneNumber + ", ");
        sb.Append("EMAIL_ADDRESS: " + emailAddress + ", ");
        sb.Append("YEAR_OF_STUDY: " + yearOfStudy + ", ");
        sb.Append("STATUS: " + status + ", ");
        sb.Append("AVERAGE_GRADE: " + String.Format("{0:0.00}", averageGrade) + ", ");
        sb.Append("ADDRESS: " + address + ", ");
        sb.Append("INDEX: " + index);
        return sb.ToString();
    }
}
