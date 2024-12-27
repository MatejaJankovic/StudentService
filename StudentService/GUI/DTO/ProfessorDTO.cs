using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentService.Model;
using StudentService.DAO;
using System.Diagnostics.Metrics;
using System.IO;
using System.Xml.Linq;
using System.Windows.Controls;
using System.Text.RegularExpressions;

namespace GUI.DTO
{
    public class ProfessorDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _surname;
        private string _name;
        private DateOnly _birthDate;
        private string _street;
        private string _number;
        private string _place;
        private string _country;
        private string _phoneNumber;
        private string _email;
        private int _idCardNumber;
        private string _degree;
        private int _yearsOfExperience;
        public List<Subject> Subjects { get; set; }

        public int Id
        {
            get
            {
                return _id;
            }
            set
            {
                if (value != _id)
                {
                    _id = value;
                    OnPropertyChanged("Id");
                }
            }
        }
        public string Surname
        {
            get
            {
                return _surname;
            }
            set
            {
                if (value != _surname)
                {
                    _surname = value;
                    OnPropertyChanged("Surname");
                }
            }
        }

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (value != _name)
                {
                    _name = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        public DateTime BirthDate
        {
            get
            {
                if (_birthDate == DateOnly.MinValue)
                {
                    return DateTime.Now;
                }
                return _birthDate.ToDateTime(TimeOnly.MinValue);
            }
            set
            {
                if (value != _birthDate.ToDateTime(TimeOnly.MinValue))
                {
                    _birthDate = DateOnly.FromDateTime(value);
                    OnPropertyChanged("BirthDate");
                }
            }
        }

        public string Street
        {
            get
            {
                return _street;
            }
            set
            {
                if (value != _street)
                {
                    _street = value;
                    OnPropertyChanged("Street");
                }
            }
        }

        public string Number
        {
            get
            {
                return _number;
            }
            set
            {
                if (value != _number)
                {
                    _number = value;
                    OnPropertyChanged("Number");
                }
            }
        }

        public string Place
        {
            get
            {
                return _place;
            }
            set
            {
                if (value != _place)
                {
                    _place = value;
                    OnPropertyChanged("Place");
                }
            }
        }

        public string Country
        {
            get
            {
                return _country;
            }
            set
            {
                if (value != _country)
                {
                    _country = value;
                    OnPropertyChanged("Country");
                }
            }
        }

        public string PhoneNumber
        {
            get
            {
                return _phoneNumber;
            }
            set
            {
                if (value != _phoneNumber)
                {
                    _phoneNumber = value;
                    OnPropertyChanged("PhoneNumber");
                }
            }
        }

        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                if (value != _email)
                {
                    _email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        public string IdCardNumber
        {
            get
            {
                return _idCardNumber.ToString();
            }
            set
            {
                if (value != _idCardNumber.ToString())
                {
                    try
                    {
                        _idCardNumber = int.Parse(value);
                    }
                    catch (Exception e)
                    {
                        _idCardNumber = 0;
                    }
                    OnPropertyChanged("IdCardNumber");
                }
            }
        }

        public string Degree
        {
            get
            {
                return _degree;
            }
            set
            {
                if (value != _degree)
                {
                    _degree = value;
                    OnPropertyChanged("Degree");
                }
            }
        }

        public string YearsOfExperience
        {
            get
            {
                return _yearsOfExperience.ToString();
            }
            set
            {
                if (value != _yearsOfExperience.ToString())
                {
                    try
                    {
                        _yearsOfExperience = int.Parse(value);
                    } catch (Exception e)
                    {
                        _yearsOfExperience = 0;
                    }
                    OnPropertyChanged("YearsOfExperience");
                }
            }
        }

        public string Error => null;
        private Regex _lettersAndNumbersRegex = new Regex("^[a-zA-Z0-9ČčĆćĐđŠšŽž]+([\\s][a-zA-Z0-9ČčĆćĐđŠšŽž]+)*$");
        private Regex _streetRegex = new Regex("^[a-zA-Z0-9ČčĆćĐđŠšŽž\\.]+([\\s][a-zA-Z0-9ČčĆćĐđŠšŽž\\.]+)*$");
        private Regex _placeCountryRegex = new Regex("^[a-zA-Z0-9ČčĆćĐđŠšŽž()]+([\\s][a-zA-Z0-9ČčĆćĐđŠšŽž()]+)*$");
        private Regex _phoneNumberRegex = new Regex("^\\+?[0-9]+$");
        private Regex _idCardNumberRegex = new Regex("^\\d*$");
        private Regex _yearsOfExperienceRegex = new Regex("^\\d*$");
        private Regex _degreeRegex = new Regex("^[a-zA-ZČčĆćĐđŠšŽž][a-zA-Z0-9ČčĆćĐđŠšŽž]*([\\s][a-zA-Z0-9ČčĆćĐđŠšŽž]+)*");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "Surname")
                {
                    if (string.IsNullOrEmpty(surname))
                        return "Surname is required";

                    Match match = _lettersAndNumbersRegex.Match(surname);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "Name")
                {
                    if (string.IsNullOrEmpty(Name))
                        return "Name is required";

                    Match match = _lettersAndNumbersRegex.Match(Name);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "Street")
                {
                    if (string.IsNullOrEmpty(Street))
                        return "Street is required";

                    Match match = _streetRegex.Match(Street);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "Number")
                {
                    if (string.IsNullOrEmpty(Number))
                        return "Number is empty";

                    Match match = _lettersAndNumbersRegex.Match(Number);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "Place")
                {
                    if (string.IsNullOrEmpty(Place))
                        return "Place is required";

                    Match match = _placeCountryRegex.Match(Place);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "Country")
                {
                    if (string.IsNullOrEmpty(Country))
                        return "Country is required";

                    Match match = _placeCountryRegex.Match(Country);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "PhoneNumber")
                {
                    if (string.IsNullOrEmpty(PhoneNumber))
                        return "PhoneNumber is required.";

                    Match match = _phoneNumberRegex.Match(PhoneNumber);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "Email")
                {
                    if (string.IsNullOrEmpty(Email))
                        return "Email is required.";
                }
                else if (columnName == "IdCardNumber")
                {
                    if (string.IsNullOrEmpty(IdCardNumber))
                        return "IdCardNumber is required.";

                    Match match = _idCardNumberRegex.Match(IdCardNumber);
                    if (!match.Success)
                        return "Not a valid number. Try again.";
                }
                else if (columnName == "Degree")
                {
                    if (string.IsNullOrEmpty(Degree))
                        return "Degree is required.";

                    Match match = _degreeRegex.Match(Degree);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "YearsOfExperience")
                {
                    if (string.IsNullOrEmpty(YearsOfExperience))
                        return "YearsOfExperience is required.";

                    Match match = _yearsOfExperienceRegex.Match(YearsOfExperience);
                    if (!match.Success)
                        return "YearsOfExperience must be a number. Try again.";
                }
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "Surname", "Name", "BirthDate", "Street",
            "Number", "Place", "Country", "PhoneNumber", "Email", "IdCardNumber", "Degree", "YearsOfExperience" };

        public bool isValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != null) return false;
                }
                return true;
            }
        }

        protected virtual void OnPropertyChanged(string v)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(v));
            }
        }
        public Professor ToProfessor()
        {
            return new Professor(_surname, _name, _birthDate, _street, _number, _place, _country, _phoneNumber,
            _email, _idCardNumber, _degree, _yearsOfExperience);
        }
        public ProfessorDTO() {}
        public ProfessorDTO(Professor professor)
        {
            Surname = professor.surname;
            Name = professor.name;
            BirthDate = professor.birthDate.ToDateTime(TimeOnly.MinValue);
            Street = professor.address.street;
            Number = professor.address.streetNumber;
            Place = professor.address.place;
            Country = professor.address.country;
            PhoneNumber = professor.phoneNumber;
            Email = professor.emailAddress;
            IdCardNumber = professor.idCardNumber.ToString();
            Degree = professor.degree;
            YearsOfExperience = professor.yearsOfExperience.ToString();
            Id = professor.id;
            Subjects = professor.subjects;
        }

        public event PropertyChangedEventHandler? PropertyChanged;



    }
}
