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
    public class SubjectDTO : INotifyPropertyChanged
    {
        public int SubjectID { get; set; }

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
        private Semester semester;
        public Semester Semester
        {
            get
            {
                return semester;
            }
            set
            {
                if (value != semester)
                {
                    semester = value;
                    OnPropertyChanged("Semester");
                }
            }
        }

        private int collegeYear;
        public int CollegeYear
        {
            get
            {
                return collegeYear;
            }
            set
            {
                if (value != collegeYear)
                {
                    collegeYear = value;
                    OnPropertyChanged("CollegeYear");
                }
            }
        }

        private int subjectProfessor;
        public int SubjectProfessor
        {
            get
            {
                return subjectProfessor;
            }
            set
            {
                if (value != subjectProfessor)
                {
                    subjectProfessor = value;
                    OnPropertyChanged("SubjectProfessor");
                }
            }
        }

        private int numberOfESPB;
        public int NumberOfESPB
        {
            get
            {
                return numberOfESPB;
            }
            set
            {
                if (value != numberOfESPB)
                {
                    numberOfESPB = value;
                    OnPropertyChanged("NumberOfESPB");
                }
            }
        }

        private List<Student> studentsWhichPassed;
        public List<Student> StudentsWhichPassed
        {
            get
            {
                return studentsWhichPassed;
            }
            set
            {
                if (value != studentsWhichPassed)
                {
                    studentsWhichPassed = value;
                    OnPropertyChanged("StudentsWhichPassed");
                }
            }
        }

        private List<Student> studentsNotPassed;
        public List<Student> StudentsNotPassed
        {
            get
            {
                return studentsNotPassed;
            }
            set
            {
                if (value != studentsNotPassed)
                {
                    studentsNotPassed = value;
                    OnPropertyChanged("StudentsNotPassed");
                }
            }
        }

        public Subject ToSubject()
        {
            return new Subject(name, semester, collegeYear, subjectProfessor, numberOfESPB, studentsWhichPassed, studentsNotPassed);
        }

        public SubjectDTO()
        {
        }

        public SubjectDTO(Subject s)
        {
            SubjectID = s.subjectID;
            name = s.name;
            semester = s.semester;
            collegeYear = s.collegeYear;
            subjectProfessor = s.subjectProfessor;
            numberOfESPB = s.numberOfESPB;
            studentsWhichPassed = s.studentsWhichPassed;
            studentsNotPassed = s.studentsNotPassed;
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