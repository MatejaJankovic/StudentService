using StudentService.Serialization;

namespace StudentService.Model
{
    public class Professor : ISerializable
    {
        public int Id { get; set; }
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
        public DateOnly DateOfBirth { get; set; }
        public Address Address { get; set; } = new();
        public string PhoneNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string SocSecNum { get; set; } = "";
        public string Title { get; set; } = "";
        public int YearsOfService { get; set; }
        public List<Subject> Subjects { get; set; } = new();
        public Department? Department { get; set; }

        public Professor() { }

        public Professor(int id, string surname, string name, DateOnly bDate, Address address,
                         string phoneNumber, string email, string socSecNum, string title, int yearsOfService)
        {
            Id = id; Surname = surname; Name = name; DateOfBirth = bDate; Address = address;
            PhoneNumber = phoneNumber; Email = email; SocSecNum = socSecNum; Title = title; YearsOfService = yearsOfService;
        }

        public Professor(string surname, string name, DateOnly bDate, Address address,
                         string phoneNumber, string email, string socSecNum, string title, int yearsOfService)
            : this(0, surname, name, bDate, address, phoneNumber, email, socSecNum, title, yearsOfService) { }

        public void FromCSV(string[] v)
        {
            Id = int.Parse(v[0]);
            Surname = v[1];
            Name = v[2];
            DateOfBirth = DateOnly.Parse(v[3]);
            Address = new Address { Id = int.Parse(v[4]) };
            PhoneNumber = v[5];
            Email = v[6];
            SocSecNum = v[7];
            Title = v[8];
            YearsOfService = int.Parse(v[9]);
            if (v.Length > 10 && int.TryParse(v[10], out int depId))
                Department = new Department { Id = depId };
        }

        public string[] ToCSV() => new[]
        {
            Id.ToString(),
            Surname,
            Name,
            DateOfBirth.ToString("yyyy-MM-dd"),
            Address.Id.ToString(),
            PhoneNumber,
            Email,
            SocSecNum,
            Title,
            YearsOfService.ToString(),
            Department?.Id.ToString() ?? ""
        };
    }
}
