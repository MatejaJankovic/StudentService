using StudentService.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace StudentService.Model
{
    public class Professor : ISerializable
    {
        public int Id { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Adress Adress { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string SocSecNum { get; set; }
        public string Title { get; set; }
        public int YearsOfService { get; set; }
        public List<Subject> Subjects { get; set; }
        public Department Department { get; set; }

        public Professor()
        {
            Subjects = new List<Subject>();
        }

        public Professor(int id,
                        string surname,
                        string name,
                        DateOnly bDate,
                        Adress adress,
                        string phoneNumber,
                        string email,
                        string socSecNum,
                        string title,
                        int yearsOfService)
        {
            Id = id;
            Surname = surname;
            Name = name;
            DateOfBirth = bDate;
            Adress = adress;
            PhoneNumber = phoneNumber;
            Email = email;
            SocSecNum = socSecNum;
            Title = title;
            YearsOfService = yearsOfService;
            Subjects = new List<Subject>();
        }

        public Professor(string surname,
                        string name,
                        DateOnly bDate,
                        Adress adress,
                        string phoneNumber,
                        string email,
                        string socSecNum,
                        string title,
                        int yearsOfService)
        {
            Surname = surname;
            Name = name;
            DateOfBirth = bDate;
            Adress = adress;
            PhoneNumber = phoneNumber;
            Email = email;
            SocSecNum = socSecNum;
            Title = title;
            YearsOfService = yearsOfService;
            Subjects = new List<Subject>();
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 10)
                throw new ArgumentException("Invalid CSV for Professor");

            Id = int.Parse(values[0]);
            Surname = values[1];
            Name = values[2];
            DateOfBirth = DateOnly.ParseExact(values[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Adress = new Adress { Id = int.Parse(values[4]) };
            PhoneNumber = values[5];
            Email = values[6];
            SocSecNum = values[7];
            Title = values[8];
            YearsOfService = int.Parse(values[9]);

            if (values.Length > 10 && !string.IsNullOrWhiteSpace(values[10]) && int.TryParse(values[10], out int depId))
            {
                Department = new Department { Id = depId };
            }
        }

        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                Surname ?? "",
                Name ?? "",
                DateOfBirth.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Adress?.Id.ToString() ?? "",
                PhoneNumber ?? "",
                Email ?? "",
                SocSecNum ?? "",
                Title ?? "",
                YearsOfService.ToString(CultureInfo.InvariantCulture),
                Department?.Id.ToString() ?? ""
            };
        }
    }
}
