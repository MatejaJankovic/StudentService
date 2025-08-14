using StudentService.Serialization;
using System;
using System.Text;

namespace StudentService.Model
{
    public class Adress : ISerializable
    {
        public int Id { get; set; }
        public string Street { get; set; }
        public string Num { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        public Adress() { }

        public Adress(int id, string street, string num, string city, string country)
        {
            Id = id;
            Street = street;
            Num = num;
            City = city;
            Country = country;
        }

        public Adress(string street, string num, string city, string country)
        {
            Street = street;
            Num = num;
            City = city;
            Country = country;
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 5)
                throw new ArgumentException("Invalid CSV for Adress");

            Id = int.Parse(values[0]);
            Street = values[1];
            Num = values[2];
            City = values[3];
            Country = values[4];
        }

        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                Street ?? "",
                Num ?? "",
                City ?? "",
                Country ?? ""
            };
        }

        public override string ToString()
            => $"{Street} {Num}, {City}, {Country}";
    }
}
