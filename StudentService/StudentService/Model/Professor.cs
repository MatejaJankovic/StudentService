using StudentService.Observer;
using StudentService.Storage.Serialization;
using StudentService.Console;
using System.Text;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentService.Model;

public class Professor : ISerializable
{
    public int id { get; set; }

    public string surname { get; set; }

    public string name { get; set; }

    public Address address { get; set; }

    public DateOnly birthDate { get; set; }

    public string emailAddress { get; set; }

    public string phoneNumber { get; set; }

    public int idCardNumber { get; set; }

    public string degree { get; set; }

    public int yearsOfExperience { get; set; }

    public List<Subject> subjects { get; set; }

    public int IdOfHeadDepartment { get; set; }

    public Professor() 
    {
        IdOfHeadDepartment = -1;
        subjects = new List<Subject>();
        address = new Address();
    }
    public Professor(string surname, string name, DateOnly date, string street, int streetNumber, string place, string country, string phoneNumber,
                    string email, int idCardNumber, string degree, int years)
    {
        IdOfHeadDepartment = -1;
        this.surname = surname;
        this.name = name;
        this.birthDate = date;
        address = new Address(street, streetNumber, place, country);
        this.phoneNumber = phoneNumber;
        this.emailAddress = email;
        this.idCardNumber = idCardNumber;
        this.degree = degree;
        this.yearsOfExperience = years;
        subjects = new List<Subject>();
    }
       
    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        surname = values[1];
        name = values[2];
        birthDate = ConsoleViewUtils.SafeParseDate(values[3]);
        phoneNumber = values[4];
        emailAddress = values[5];
        idCardNumber = int.Parse(values[6]);
        degree = values[7];
        yearsOfExperience = int.Parse(values[8]);
        address.street = values[9];
        address.streetNumber = int.Parse(values[10]);
        address.place = values[11];
        address.country = values[12];
        IdOfHeadDepartment = int.Parse(values[13]);
        /*if (!string.IsNullOrWhiteSpace(values[9]))
        {
            subjects = values[9]
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToList();
        }
        else
        {
            subjects = new List<int>(); // Initialize as an empty list if they teach no subjects
        }*/

    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            surname,
            name,
            birthDate.ToString(),
            phoneNumber,
            emailAddress,
            idCardNumber.ToString(),
            degree,
            yearsOfExperience.ToString(),
            address.street,
            address.streetNumber.ToString(),
            address.place,
            address.country,
            IdOfHeadDepartment.ToString()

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
        sb.Append("ID_CARD_NUMBER: " + idCardNumber + ", ");
        sb.Append("DEGREE: " + degree + ", ");
        sb.Append("YEARS_OF_EXPERIENCE: " + yearsOfExperience + ", ");
        sb.Append("ADDRESS: " + address + ", ");
        sb.Append("ID_OF_HEAD_DEPARTMENT: " + IdOfHeadDepartment);


        return sb.ToString();
    }

}
