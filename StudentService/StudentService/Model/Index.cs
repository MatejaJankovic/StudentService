using StudentService.Serialization;
using System.Text;

namespace StudentService.Model;

class Index : ISerializable
{
    public string majorDesignation { get; set; }

    public int enrollmentNumber { get; set; }

    public int yearOfEnrollment { get; set; }    

    public Index() { }
    public Index(string majorDesignation, int enrollmentNumber, int yearOfEnrollment)
    {
        this.majorDesignation = majorDesignation;
        this.enrollmentNumber = enrollmentNumber;   
        this.yearOfEnrollment = yearOfEnrollment;
    }  

    public void FromCSV(string[] values)
    {
        majorDesignation = values[0];
        enrollmentNumber = int.Parse(values[1]);
        yearOfEnrollment = int.Parse(values[2]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            majorDesignation,
            enrollmentNumber.ToString(),
            yearOfEnrollment.ToString()
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("MAJOR_DESIGNATION: " + majorDesignation + ", ");
        sb.Append("ENROLLMENT_NUMBER: " + enrollmentNumber + ", ");
        sb.Append("YEAR_OF_ENROLLMENT: " + yearOfEnrollment);
       
        return sb.ToString();
    }
}
