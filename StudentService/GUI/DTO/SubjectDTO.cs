using StudentService.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GUI.DTO
{
    public class SubjectDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _subjectCode;
        private string _name;
        private Semester _semester;
        private int _collegeYear;
        private int _professorID;
        private int _espb;
        private string _subjectCodeName;
        public Professor? Professor { get; set; }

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
                    OnPropertyChanged("ID");
                }
            }
        }

        public string SubjectCodeName
        {
            get
            {
                return _subjectCodeName;
            }
            set
            {
                if (_subjectCode != null && _name != null)
                {
                    _subjectCodeName = _subjectCode + " - " + _name;
                    OnPropertyChanged("SubjectCodeName");
                }
            }
        }

        public string SubjectCode
        {
            get
            {
                return _subjectCode;
            }
            set
            {
                if (value != _subjectCode)
                {
                        _subjectCode = value;
                    OnPropertyChanged("SubjectCode");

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

        public Semester Semester
        {
            get
            {
                return _semester;
            }
            set
            {
                if (value != _semester)
                {
                    _semester = value;
                    OnPropertyChanged("Semester");
                }
            }
        }
        
        public int CollegeYear
        {
            get
            {
                return _collegeYear;
            }
            set
            {
                if (value != _collegeYear)
                {
                    _collegeYear = value;
                    OnPropertyChanged("CollegeYear");
                }
            }
        }
        
        public int ProfessorID
        {
            get
            {
                return _professorID;
            }
            set
            {
                if (value != _professorID)
                {
                    try
                    {
                        _professorID = value;
                        OnPropertyChanged("ProfessorID");
                    }catch (Exception ex)
                    {
                        _professorID = -1;
                    }
                }
            }
        }
        
        public int Espb
        {
            get
            {
                return _espb;
            }
            set
            {
                if (value != _espb)
                {
                    _espb = value;
                    OnPropertyChanged("Espb");
                }
            }
        }

        public string Error => null;

        private Regex _SubjectCodeRegex = new Regex("^[a-zA-Z0-9/ ]+$");
        private Regex _ProfessorRegex = new Regex("^-1$|^[0-9]+$");
        private Regex _NameRegex = new Regex("^[A-Za-z0-9- ČčĆćĐđŠšŽž/]+$");
        private Regex _YearRegex = new Regex("^[1-9][0-9]*$");

        public string this[string columnName]
        {
            get
            {
                if (columnName == "SubjectCode")
                {
                    if (string.IsNullOrEmpty(SubjectCode))
                        return "SubjectCode is required";

                    Match match = _SubjectCodeRegex.Match(SubjectCode);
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
                else if (columnName == "CollegeYear")
                {
                    if (CollegeYear <= 0)
                        return "CollegeYear is required";

                    Match match = _YearRegex.Match(CollegeYear.ToString());
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "ProfessorID")
                {
                    if (string.IsNullOrEmpty(ProfessorID.ToString()))
                        return "ProfessorID is required";

                    Match match = _ProfessorRegex.Match(ProfessorID.ToString());
                    if (!match.Success)
                        return "Format not good. Try again.";
                }
                else if (columnName == "Espb")
                {
                    if (Espb <= 0)
                        return "Espb is required";
                }
                return null;
            }
        }

        private readonly string[] _validatedProperties = { "SubjectCode", "Name", "CollegeYear", "ProfessorID", "Espb" };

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
        private void OnPropertyChanged(string v)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(v));
            }
        }

        public Subject ToSubject()
        {
            return new Subject(_subjectCode, _name, _semester, _collegeYear, _espb, _professorID);
        }

        public SubjectDTO() { }
        public SubjectDTO(Subject subject)
        {
            SubjectCode = subject.subjectCode;
            Name = subject.name;
            Semester = subject.semester;
            CollegeYear = subject.collegeYear;
            ProfessorID = subject.professorID;
            Espb = subject.ESPB;
            Id = subject.id;
            Professor = subject.professor;
            _subjectCodeName = subject.subjectCode + " - " + subject.name;

        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
