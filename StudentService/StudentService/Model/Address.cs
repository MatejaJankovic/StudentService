using StudentService.Serialization;
using System.Text;

namespace StudentService.Model
{
    public class Address : ISerializable
    {
        public int Id { get; set; }
        public string Street { get; set; } = "";
        public string Number { get; set; } = "";
        public string City { get; set; } = "";
        public string Country { get; set; } = "";

        public Address() { }
        public Address(int id, string street, string num, string city, string country)
        { Id = id; Street = street; Number = num; City = city; Country = country; }

        public Address(string street, string num, string city, string country)
        { Street = street; Number = num; City = city; Country = country; }

        public void FromCSV(string[] v)
        {
            Id = int.Parse(v[0]);
            Street = v[1];
            Number = v[2];
            City = v[3];
            Country = v[4];
        }

        public string[] ToCSV() => new[]
        {
            Id.ToString(), Street, Number, City, Country
        };

        public override string ToString()
            => new StringBuilder()
                .Append($"ID: {Id}, ")
                .Append($"Street: {Street}, ")
                .Append($"Num: {Number}, ")
                .Append($"City: {City}, ")
                .Append($"Country: {Country}.")
                .ToString();
    }
}
