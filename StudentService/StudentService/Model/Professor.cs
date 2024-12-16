using StudentService.Model.DAO;
using StudentService.Storage.Serialization;
using System.Globalization;
using System.Text;
using StudentService.Controller;

namespace StudentService.Model;

public class Professor : ISerializable
{
    public int id { get; set; }

    public string surname { get; set; }

    public string name { get; set; }

    public string address { get; set; }

    public DateOnly birthDate { get; set; }

    public string emailAddress { get; set; }

    public string phoneNumber { get; set; }

    public int idCardNumber { get; set; }

    //Zvanje???
    public string degree { get; set; }

    public int yearsOfExperience { get; set; }

    public List<int> subjects { get; set; }


    public Professor() { }
    public Professor(int id, string surname, string name, string address, DateOnly birthDate, string emailAddress, string phoneNumber, int idCardNumber, string degree, int yearsOfExperience, List<int> subjects)
    {
        this.id = id;
        this.surname = surname;
        this.name = name;
        this.address = address;
        this.birthDate = birthDate;
        this.emailAddress = emailAddress;
        this.phoneNumber = phoneNumber;
        this.idCardNumber = idCardNumber;
        this.degree = degree;
        this.yearsOfExperience = yearsOfExperience;
        this.subjects = subjects;
    }
    public Professor(string surname, string name, string address, DateOnly birthDate, string emailAddress, string phoneNumber, int idCardNumber, string degree, int yearsOfExperience, List<int> subjects)
    {
        this.surname = surname;
        this.name = name;
        this.address = address;
        this.birthDate = birthDate;
        this.emailAddress = emailAddress;
        this.phoneNumber = phoneNumber;
        this.idCardNumber = idCardNumber;
        this.degree = degree;
        this.yearsOfExperience = yearsOfExperience;
        this.subjects = subjects;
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
        idCardNumber = int.Parse(values[7]);
        degree = values[8];
        yearsOfExperience = int.Parse(values[9]);
        if (!string.IsNullOrWhiteSpace(values[10]))
        {
            subjects = values[10]
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();
        }
        else
        {
            subjects = new List<int>(); // Initialize as an empty list if they teach no subjects
        }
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
            idCardNumber.ToString(),
            degree,
            yearsOfExperience.ToString(),
            string.Join(",", subjects)
 
        };
        return csvValues;
    }

    public override string ToString()
    {
        

        StringBuilder sb = new StringBuilder();
        sb.Append("ID: " + id + " ");
        sb.Append(Environment.NewLine);
        sb.Append("SURNAME: " + surname + " ");
        sb.Append(Environment.NewLine);
        sb.Append("NAME: " + name + " ");
        sb.Append(Environment.NewLine);
        sb.Append("ADDRESS: " + address + " ");
        sb.Append(Environment.NewLine);
        sb.Append("BIRTH_DATE: " + birthDate + " ");
        sb.Append(Environment.NewLine);
        sb.Append("EMAIL_ADDRESS: " + emailAddress + " ");
        sb.Append(Environment.NewLine);
        sb.Append("PHONE_NUMBER: " + phoneNumber + " ");
        sb.Append(Environment.NewLine);
        sb.Append("ID_CARD_NUMBER: " + idCardNumber + " ");
        sb.Append(Environment.NewLine);
        sb.Append("DEGREE: " + degree + " ");
        sb.Append(Environment.NewLine);
        sb.Append("YEARS_OF_EXPERIENCE: " + yearsOfExperience + " ");
        //sb.Append("SUBJECTS: ");
        
        return sb.ToString();
    }
}
