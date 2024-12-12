using StudentService.Storage.Serialization;
using System.Text;

namespace StudentService.Model;

public class Index : ISerializable
{

    public int id { get; set; }
    public string majorDesignation { get; set; }

    public int enrollmentNumber { get; set; }

    public int yearOfEnrollment { get; set; }    

    public Index() { }
    public Index(int id, string majorDesignation, int enrollmentNumber, int yearOfEnrollment)
    {
        this.id = id;
        this.majorDesignation = majorDesignation;
        this.enrollmentNumber = enrollmentNumber;   
        this.yearOfEnrollment = yearOfEnrollment;
    }
    public Index(string majorDesignation, int enrollmentNumber, int yearOfEnrollment)
    {
        this.majorDesignation = majorDesignation;
        this.enrollmentNumber = enrollmentNumber;
        this.yearOfEnrollment = yearOfEnrollment;
    }
    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        majorDesignation = values[1];
        enrollmentNumber = int.Parse(values[2]);
        yearOfEnrollment = int.Parse(values[3]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            majorDesignation,
            enrollmentNumber.ToString(),
            yearOfEnrollment.ToString()
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("ID: " + id + ", ");
        sb.Append("MAJOR_DESIGNATION: " + majorDesignation + ", ");
        sb.Append("ENROLLMENT_NUMBER: " + enrollmentNumber + ", ");
        sb.Append("YEAR_OF_ENROLLMENT: " + yearOfEnrollment);
       
        return sb.ToString();
    }
}
