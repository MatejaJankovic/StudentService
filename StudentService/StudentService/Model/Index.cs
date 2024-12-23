using StudentService.Storage.Serialization;
using System.Text;

namespace StudentService.Model;

public class Index : ISerializable
{

    public int id { get; set; }
    public string studyProgrammeDesignation { get; set; }

    public int enrollmentNumber { get; set; }

    public int enrollmentYear { get; set; }    

    public Index() { }
    public Index(string studyProgrammeDesignation, int enrollmentNumber, int enrollmentYear)
    {
        this.studyProgrammeDesignation = studyProgrammeDesignation;
        this.enrollmentNumber = enrollmentNumber;
        this.enrollmentYear = enrollmentYear;
    }
    public void FromCSV(string[] values)
    {
        studyProgrammeDesignation = values[0];
        enrollmentNumber = int.Parse(values[1]);
        enrollmentYear = int.Parse(values[2]);
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            studyProgrammeDesignation,
            enrollmentNumber.ToString(),
            enrollmentYear.ToString()
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("STUDY_PROGRAMME_DESIGNATION: " + studyProgrammeDesignation + ", ");
        sb.Append("ENROLLMENT_NUMBER: " + enrollmentNumber + ", ");
        sb.Append("ENROLLMENT_YEAR: " + enrollmentYear);
       
        return sb.ToString();
    }
    public string WPFAppToString()
    {
        return $"{studyProgrammeDesignation}-{enrollmentNumber}-{enrollmentYear}";
    }
}
