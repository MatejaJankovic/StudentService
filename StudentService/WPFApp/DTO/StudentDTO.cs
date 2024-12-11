using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentService.Model;

namespace WPFApp.DTO
{
    public class StudentDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string surname;
        public string Surname
        {
            get
            {
                return surname;
            }
            set
            {
                if (value != surname)
                {
                    surname = value;
                    OnPropertyChanged("Surname");
                }
            }
        }
        private string name;
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (value != name)
                {
                    name = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        private string address;
        public string Address
        {
            get
            {
                return address;
            }
            set
            {
                if (value != address)
                {
                    address = value;
                    OnPropertyChanged("Address");
                }
            }
        }

        private DateOnly birthDate;
        public DateOnly BirthDate
        {
            get
            {
                return birthDate;
            }
            set
            {
                if (value != birthDate)
                {
                    birthDate = value;
                    OnPropertyChanged("BirthDate");
                }
            }
        }

        private string emailAddress;
        public string EmailAddress
        {
            get
            {
                return emailAddress;
            }
            set
            {
                if (value != emailAddress)
                {
                    emailAddress = value;
                    OnPropertyChanged("EmailAddress");
                }
            }
        }

        private string phoneNumber;
        public string PhoneNumber
        {
            get
            {
                return phoneNumber;
            }
            set
            {
                if (value != phoneNumber)
                {
                    phoneNumber = value;
                    OnPropertyChanged("PhoneNumber");
                }
            }
        }

        private string indexNumber;
        public string IndexNumber
        {
            get
            {
                return indexNumber;
            }
            set
            {
                if (value != indexNumber)
                {
                    indexNumber = value;
                    OnPropertyChanged("IndexNumber");
                }
            }
        }

        private int yearOfStudy;
        public int YearOfStudy
        {
            get
            {
                return yearOfStudy;
            }
            set
            {
                if (value != yearOfStudy)
                {
                    yearOfStudy = value;
                    OnPropertyChanged("YearOfStudy");
                }
            }
        }

        private FinancingStatus status;
        public FinancingStatus Status
        {
            get
            {
                return status;
            }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged("Status");
                }
            }
        }

        private float averageGrade;
        public float AverageGrade
        {
            get
            {
                return averageGrade;
            }
            set
            {
                if (value != averageGrade)
                {
                    averageGrade = value;
                    OnPropertyChanged("AverageGrade");
                }
            }
        }

        private List<int> completedSubjectsGrades;
        public List<int> CompletedSubjectsGrades
        {
            get
            {
                return completedSubjectsGrades;
            }
            set
            {
                if (value != completedSubjectsGrades)
                {
                    completedSubjectsGrades = value;
                    OnPropertyChanged("CompletedSubjectsGrades");
                }
            }
        }

        private List<Subject> uncompletedSubjects;
        public List<Subject> UncompletedSubjects
        {
            get
            {
                return uncompletedSubjects;
            }
            set
            {
                if (value != uncompletedSubjects)
                {
                    uncompletedSubjects = value;
                    OnPropertyChanged("UncompletedSubjects");
                }
            }
        }

        public Student ToStudent()
        {
            return new Student(surname, name, address, birthDate, emailAddress, phoneNumber, indexNumber, yearOfStudy, status, averageGrade, completedSubjectsGrades, uncompletedSubjects );
        }

        public StudentDTO()
        {
        }

        public StudentDTO(Student p)
        {
            Id = p.id;
            Name = p.name;
            Address = p.address;
            BirthDate = p.birthDate;
            EmailAddress = p.emailAddress;
            PhoneNumber = p.phoneNumber;
            IndexNumber = p.indexNumber;
            YearOfStudy = p.yearOfStudy;
            Status = p.status;
            AverageGrade = p.averageGrade;
            CompletedSubjectsGrades = p.completedSubjectsGrades;
            UncompletedSubjects = p.uncompletedSubjects;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}