using StudentService.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI.DTO
{
    public class GradeDTO : INotifyPropertyChanged
    {
        private int _id;
        private int _studentID;
        private int _subjectID;
        private int _subjectCode;
        private string _subjectName;
        private int _espb;
        private int _grade;
        private DateOnly _date;

        public int ID
        {
            get
            {
                return _id;
            }
            set
            {
                if(value != _id)
                {
                    _id = value;
                    OnPropertyChanged("ID");
                }
            }
        }
        
        public string SubjectName
        {
            get { return _subjectName; }
            set
            {
                if( value != _subjectName)
                {
                    _subjectName = value;
                    OnPropertyChanged("SubjectName");
                }
            }
        }

        public string SubjectCode
        {
            get
            {
                return _subjectCode.ToString();
            }
            set
            {
                if (value != _subjectCode.ToString())
                {
                    try
                    {
                        _subjectCode = int.Parse(value);
                    }
                    catch (Exception e)
                    {
                        _subjectCode = 0;
                    }
                    OnPropertyChanged("SubjectCode");

                }
            }
        }
        public int Espb
        {
            get { return _espb; }
            set
            {
                if(value != _espb)
                {
                    _espb = value;
                    OnPropertyChanged("Espb");
                }
            }
        }
        public int StudentID
        {
            get
            {
                return _studentID;
            }
            set
            {
                if(value != _studentID)
                {
                    _studentID = value;
                    OnPropertyChanged("StudentID");
                }
            }
        }

        public int SubjectID
        {
            get
            {
                return _subjectID;
            }
            set
            {
                if( value != _subjectID)
                {
                    _subjectID = value;
                    OnPropertyChanged("SubjectID");
                }
            }
        }
        public int Grade
        {
            get
            {
                return _grade;
            }
            set
            {
                if(value != _grade)
                {
                    _grade = value;
                    OnPropertyChanged("Grade");
                }
            }
        }

        public string Date
        {
            get
            {
                return _date.ToString();
            }
            set
            {
                if(value != _date.ToString())
                {
                    _date = DateOnly.Parse(value);
                    OnPropertyChanged("Date");
                }
            }
        }

        public DateOnly DateProbni
        {
            get
            {
                return _date;
            }
            set
            {
                if (value != _date)
                {
                    _date = value;
                    OnPropertyChanged("DateProbni");
                }
            }
        }

        private void OnPropertyChanged(string v)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(v));
            }
        }

        public Grade ToGrade()
        {
            return new Grade(_studentID, _subjectID, _grade, _date);
        }
        public GradeDTO() {}

        public GradeDTO(Grade grade, Subject subject)
        {
            ID = grade.id;
            StudentID = grade.studentID;
            SubjectID = grade.subjectID;
            Grade = grade.grade;
            Date = grade.examDate.ToString();
            SubjectCode = subject.subjectCode.ToString();
            SubjectName = subject.name;
            Espb = subject.ESPB;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
