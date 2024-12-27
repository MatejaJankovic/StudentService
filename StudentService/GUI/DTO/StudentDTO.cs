using StudentService.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace GUI.DTO
{
    public class StudentDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }
        private string _name;
        private string _surname;
        private DateOnly _birthDate;
        private string _street;
        private string _number;
        private string _place;
        private string _country;
        private string _phoneNumber;
        private string _email;
        private string _studyProgrammeDesignation;
        private int _enrollmentNumber;
        private int _enrollmentYear;
        private int _yearOfStudy;
        private FinancingStatus _status;
        private double _averageGrade;
        private StudentService.Model.Index _index;
        public List<Grade> Grades { get; set; }
        public List<Subject> UncompletedSubjects { get; set; }

        public string Index
        {
            get
            {
                return _index.GUIToString();
            }
            set
            {
                if(_enrollmentNumber != 0 && _enrollmentYear != 0 && _studyProgrammeDesignation != null)
                {
                    _index = new StudentService.Model.Index(_studyProgrammeDesignation, _enrollmentNumber, _enrollmentYear);
                    OnPropertyChanged("Index");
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
                if(_birthDate == DateOnly.MinValue)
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

        public string StudyProgrammeDesignation
        {
            get
            {
                return _studyProgrammeDesignation;
            }
            set
            {
                if (value != _studyProgrammeDesignation)
                {
                    _studyProgrammeDesignation = value;
                    OnPropertyChanged("StudyProgrammeDesignation");
                }
            }
        }

        public string EnrollmentNumber
        {
            get
            {
                return _enrollmentNumber.ToString();
            }
            set
            {
                if(value != _enrollmentNumber.ToString())
                {
                    if (value == "")
                    {
                        _enrollmentNumber = 0;
                    }
                    else
                    {
                        try
                        {
                            _enrollmentNumber = int.Parse(value);
                        }catch
                        {
                            _enrollmentNumber = 0;
                        }

                    }
                    OnPropertyChanged("EnrollmentNumber");
                }
            }
        }

        public string EnrollmentYear
        {
            get
            {
                return _enrollmentYear.ToString();
            }
            set
            {
                if(value != _enrollmentYear.ToString())
                {
                    if (value == "")
                    {
                        _enrollmentYear = 0;
                    }
                    else
                    {
                        try
                        {
                            _enrollmentYear = int.Parse(value);
                        }catch
                        {
                            _enrollmentYear = 0;
                        }
                    }
                    OnPropertyChanged("EnrollmentYear");
                }
            }
        }

        public string YearOfStudy
        {
            get
            {
                return _yearOfStudy.ToString();
            }
            set
            {
                if(value != _yearOfStudy.ToString())
                {
                    if(value == "")
                    {
                        _yearOfStudy = 0;
                    }
                    else
                    {
                        try
                        {
                            _yearOfStudy = int.Parse(value);
                        }
                        catch
                        {
                            _yearOfStudy = 0;
                        }

                    }
                    OnPropertyChanged("YearOfStudy");
                }
            }
        }

        public FinancingStatus Status
        {
            get
            {
                return _status;
            }
            set
            {
                if(value != _status)
                {
                    _status = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        public double AverageGrade
        {
            get
            {
                return _averageGrade;
            }
            set
            {
                if(value != _averageGrade)
                {
                        try
                        {
                            _averageGrade = value;
                        }catch
                        {
                            _averageGrade = 0;
                        }
                    OnPropertyChanged("AverageGrade");
                }
            }
        }
        public string Error => null;

        private Regex _NameRegex = new Regex("^[A-Za-z0-9- ČčĆćĐđŠšŽž]+$");
        private Regex _SurnameRegex = new Regex("^[A-Za-z0-9- ČčĆćĐđŠšŽž]+$");
        private Regex _PhoneNumberRegex = new Regex("^\\+?[0-9]+[0-9- ]*$");
        private Regex _EmailRegex = new Regex("^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}$");
        private Regex _StudyProgrammeDesignationRegex = new Regex("^[A-Za-z0-9]+$");
        private Regex _EnrollmentNumberkRegex = new Regex("^[0-9]+$");
        private Regex _EnrollmentYearRegex = new Regex("^[12]{1}[0-9]{3,3}$");
        private Regex _YearOfStudyRegex = new Regex("^[1-9][0-9]?$");
        private Regex _StreetRegex = new Regex("^[A-Za-z0-9- ČčĆćĐđŠšŽž.]+$");
        private Regex _NumberRegex = new Regex("^[a-zA-Z0-9/ ]+$");
        public string this[string columnName]
        {
            get
            {
                if (columnName == "Surname")
                {
                    if (string.IsNullOrEmpty(Surname))
                        return "Surname is required";

                    Match match = _SurnameRegex.Match(Surname);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Name")
                {
                    if (string.IsNullOrEmpty(Name))
                        return "Name is required";

                    Match match = _NameRegex.Match(Name);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Street")
                {
                    if (string.IsNullOrEmpty(Street))
                        return "Street is required";

                    Match match = _StreetRegex.Match(Street);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Number")
                {
                    if (string.IsNullOrEmpty(Number))
                        return "Number is required";

                    Match match = _NumberRegex.Match(Number);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Place")
                {
                    if (string.IsNullOrEmpty(Place))
                        return "Place is required";

                    Match match = _StreetRegex.Match(Place);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "Country")
                {
                    if (string.IsNullOrEmpty(Country))
                        return "Country is required";

                    Match match = _StreetRegex.Match(Country);
                    if (!match.Success)
                        return "Format not good. Try again.";

                }
                else if (columnName == "PhoneNumber")
                {
                    if (string.IsNullOrEmpty(PhoneNumber))
                        return "PhoneNumber is required";

                    Match match = _PhoneNumberRegex.Match(PhoneNumber);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "Email")
                {
                    if (string.IsNullOrEmpty(Email))
                        return "Email is required";

                    Match match = _EmailRegex.Match(Email);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "StudyProgrammeDesignation")
                {
                    if (string.IsNullOrEmpty(StudyProgrammeDesignation))
                        return "StudyProgrammeDesignation is required";

                    Match match = _StudyProgrammeDesignationRegex.Match(StudyProgrammeDesignation);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "EnrollmentNumber")
                {
                    if (string.IsNullOrEmpty(EnrollmentNumber))
                        return "EnrollmentNumber is required";

                    Match match = _EnrollmentNumberkRegex.Match(EnrollmentNumber);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "EnrollmentYear")
                {
                    if (string.IsNullOrEmpty(EnrollmentYear))
                        return "EnrollmentYear is required";

                    Match match = _EnrollmentYearRegex.Match(EnrollmentYear);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "YearOfStudy")
                {
                    if (string.IsNullOrEmpty(YearOfStudy))
                        return "YearOfStudy is required";

                    Match match = _YearOfStudyRegex.Match(YearOfStudy);
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "Surname", "Name", "Street", "Number", "Place", "Country", "PhoneNumber", "Email", "StudyProgrammeDesignation",
            "EnrollmentNumber", "EnrollmentYear", "YearOfStudy"};
        public bool IsValid
        {
            get
            {
                foreach (var property in _validatedProperties)
                {
                    if (this[property] != null)
                        return false;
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

        public Student ToStudent()
        {
            return new Student(_surname, _name, _birthDate, _street, _number, _place, _country, _phoneNumber,
                _email, _studyProgrammeDesignation, _enrollmentNumber, _enrollmentYear, _yearOfStudy, _status);
        }
        public StudentDTO() {}
        public StudentDTO(Student student)
        {
            Id = student.id;
            Surname = student.surname;
            Name = student.name;
            BirthDate = student.birthDate.ToDateTime(TimeOnly.MinValue);
            Street = student.address.street;
            Number = student.address.streetNumber;
            Place = student.address.place;
            Country = student.address.country;
            PhoneNumber = student.phoneNumber;
            Email = student.emailAddress;
            Status = student.status;
            AverageGrade = student.averageGrade;
            YearOfStudy = student.yearOfStudy.ToString();
            EnrollmentNumber = student.index.enrollmentNumber.ToString();
            EnrollmentYear = student.index.enrollmentYear.ToString();
            StudyProgrammeDesignation = student.index.studyProgrammeDesignation;
            Index = student.index.studyProgrammeDesignation + "-" + student.index.enrollmentNumber + "-" + student.index.enrollmentYear;
            _index = new StudentService.Model.Index(_studyProgrammeDesignation, _enrollmentNumber, _enrollmentYear);
            Grades = student.grades;
            UncompletedSubjects = student.uncompletedSubjects;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
