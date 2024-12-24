using StudentService.Storage.Serialization;
using System.Diagnostics.Metrics;
using System.IO;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentService.Model;

public class Address : ISerializable
{
    public int id { get; set; }
    public string street { get; set; }

    public int streetNumber { get; set; }

    public string place { get; set; }

    public string country { get; set; }

    public Address() { }

    public Address(string street, int streetNumber, string place, string country)
    {
        this.street = street;
        this.streetNumber = streetNumber;
        this.place = place;
        this.country = country;
    }

    public void FromCSV(string[] values)
    {
        street = values[1];
        streetNumber = int.Parse(values[2]);
        place = values[3];
        country = values[4];
    }

    public string[] ToCSV()
    {
        string[] csvValues =
        {
            street,
            streetNumber.ToString(),
            place,
            country
        };
        return csvValues;
    }

    public override string ToString()
    {
        return $"Street: {street,10} | Number: {streetNumber,2} | Place: {place,6} | Country: {country,6}";
    }
}
