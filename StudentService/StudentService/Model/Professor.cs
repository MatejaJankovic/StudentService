using StudentService.Serialization;
using System.Text;

namespace StudentService.Model;

class Professor : ISerializable
{
    public int id { get; set; }

    public string surname { get; set; }

    public string name { get; set; }

    public string address { get; set; }

    public DateTime birthDate { get; set; }

    public string emailAddress { get; set; }

    public string phoneNumber { get; set; }

    public int idCardNumber { get; set; }

    //Zvanje???
    public string degree { get; set; }

    public float yearsOfExperience { get; set; }

    public List<Subject> subjects { get; set; }


    public Professor() { }
    public Professor(int id, string surname, string name, string address, DateTime birthDate, string emailAddress, string phoneNumber, int idCardNumber, string degree, float yearsOfExperience, List<Subject> subjects)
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
    public Professor(string surname, string name, string address, DateTime birthDate, string emailAddress, string phoneNumber, int idCardNumber, string degree, float yearsOfExperience, List<Subject> subjects)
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
        birthDate = DateTime.Parse(values[4]);
        emailAddress = values[5];
        phoneNumber = values[6];
        idCardNumber = int.Parse(values[7]);
        degree = values[8];
        yearsOfExperience = float.Parse(values[9]);
        //subjects = values[10];
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            surname,
            name,
            address,
            birthDate.ToString(),
            emailAddress,
            phoneNumber,
            idCardNumber.ToString(),
            degree,
            yearsOfExperience.ToString(),
            //subjects.ToString(),
 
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
        sb.Append("ID_CARD_NUMBER: " + idCardNumber + ", ");
        sb.Append("DEGREE: " + degree + ", ");
        sb.Append("YEARS_OF_EXPERIENCE: " + yearsOfExperience + ", ");
        sb.Append("SUBJECTS: ");
        foreach (Subject s in subjects)
        {
            sb.Append($"{s.name}, ");
        }
        return sb.ToString();
    }
}
