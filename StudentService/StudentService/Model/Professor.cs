using StudentService.DAO;
using System.Globalization;
using System.Text;
using StudentService.Console;
using StudentService.Storage.Serialization;
using System.Xml.Linq;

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
        return $"Id: {id,5} | Surname: {surname,2} | Name: {name,2} | birthDate: {birthDate,2} | PhoneNumber: {phoneNumber,2} | E-mail: {emailAddress,2} | IDCardNumber: {idCardNumber,2} | Degree: {degree,2} | YearsOfExperience: {yearsOfExperience,2} | {address} | IDOfHeadDepartment: {IdOfHeadDepartment,2}";
    }

}
