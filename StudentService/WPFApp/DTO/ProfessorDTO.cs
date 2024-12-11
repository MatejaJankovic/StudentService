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
    public class ProfessorDTO : INotifyPropertyChanged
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

        private int idCardNumber;
        public int IdCardNumber
        {
            get
            {
                return idCardNumber;
            }
            set
            {
                if (value != idCardNumber)
                {
                    idCardNumber = value;
                    OnPropertyChanged("IdCardNumber");
                }
            }
        }

        private string degree;
        public string Degree
        {
            get
            {
                return degree;
            }
            set
            {
                if (value != degree)
                {
                    degree = value;
                    OnPropertyChanged("Degree");
                }
            }
        }

        private int yearsOfExperience;
        public int YearsOfExperience
        {
            get
            {
                return yearsOfExperience;
            }
            set
            {
                if (value != yearsOfExperience)
                {
                    yearsOfExperience = value;
                    OnPropertyChanged("YearsOfExperience");
                }
            }
        }

        private List<int> subjects;
        public List<int> Subjects
        {
            get
            {
                return subjects;
            }
            set
            {
                if (value != subjects)
                {
                    subjects = value;
                    OnPropertyChanged("Subjects");
                }
            }
        }

        public Professor ToProfessor()
        {
            return new Professor(surname, name, address, birthDate, emailAddress, phoneNumber, idCardNumber, degree, yearsOfExperience, subjects);
        }

        public ProfessorDTO()
        {
        }

        public ProfessorDTO(Professor p)
        {
            Id = p.id;  
            Name = p.name;  
            Address = p.address;
            BirthDate = p.birthDate;
            EmailAddress = p.emailAddress;
            PhoneNumber = p.phoneNumber;
            Degree = p.degree;
            YearsOfExperience = p.yearsOfExperience;
            Subjects = p.subjects;  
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