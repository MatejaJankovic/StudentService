using StudentService.Storage.Serialization;
using System.Text;

namespace StudentService.Model;

public class Address : ISerializable
{
    public int id { get; set; }
    public string street { get; set; }

    public int streetNumber { get; set; }

    public string place { get; set; }  
    
    public string country { get; set; }

    public Address() { }

    public Address(int id, string street, int streetNumber, string place, string country)
    {
        this.id = id;
        this.street = street;
        this.streetNumber = streetNumber;
        this.place = place;
        this.country = country;
    }
    public Address(string street, int streetNumber, string place, string country)
    {
        this.street = street;
        this.streetNumber = streetNumber;
        this.place = place;
        this.country = country;
    }

    public void FromCSV(string[] values)
    {
        id = int.Parse(values[0]);
        street = values[1];
        streetNumber = int.Parse(values[2]);
        place = values[3];
        country = values[4];
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            id.ToString(),
            street,
            streetNumber.ToString(),
            place,
            country
        };
        return csvValues;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("STREET: " + street + ", ");
        sb.Append("STREET_NUMBER: " + streetNumber + ", ");
        sb.Append("PLACE: " + place + ", ");
        sb.Append("COUNTRY: " + country);

        return sb.ToString();
    }
}
