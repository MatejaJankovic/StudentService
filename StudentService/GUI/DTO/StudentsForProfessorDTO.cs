using StudentService.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI.DTO
{
    public class StudentsForProfessorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        private string _name;
        private string _surname;
        private string _studyProgrammeDesignation;
        private int _enrollmentNumber;
        private int _enrollmentYear;
        private StudentService.Model.Index _index;

        public string Index
        {
            get
            {
                return _index.GUIToString();
            }
            set
            {
                if (_enrollmentNumber != 0 && _enrollmentYear != 0 && _studyProgrammeDesignation != null)
                {
                    _index = new StudentService.Model.Index(_studyProgrammeDesignation, _enrollmentNumber, _enrollmentYear);
                    OnPropertyChanged("Index");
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
                if (value != _enrollmentNumber.ToString())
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
                        }
                        catch (Exception e)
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
                if (value != _enrollmentYear.ToString())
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
                        }
                        catch (Exception e)
                        {
                            _enrollmentYear = 0;
                        }
                    }
                    OnPropertyChanged("EnrollmentYear");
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

        protected virtual void OnPropertyChanged(string v)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(v));
            }
        }

        public StudentsForProfessorDTO() {}

        public StudentsForProfessorDTO(Student student)
        {
            Id = student.id;
            Surname = student.surname;
            Name = student.name;
            EnrollmentNumber = student.index.enrollmentNumber.ToString();
            EnrollmentYear = student.index.enrollmentYear.ToString();
            StudyProgrammeDesignation = student.index.studyProgrammeDesignation;
            Index = student.index.studyProgrammeDesignation + "-" + student.index.enrollmentNumber + "-" + student.index.enrollmentYear;
            _index = new StudentService.Model.Index(_studyProgrammeDesignation, _enrollmentNumber, _enrollmentYear);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
