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
    public class GradeDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private int student;
        public int Student
        {
            get
            {
                return student;
            }
            set
            {
                if (value != student)
                {
                    student = value;
                    OnPropertyChanged("Student");
                }
            }
        }

        private int subject;
        public int Subject
        {
            get
            {
                return subject;
            }
            set
            {
                if (value != subject)
                {
                    subject = value;
                    OnPropertyChanged("Subject");
                }
            }
        }

        private int grade;
        public int Grade
        {
            get
            {
                return grade;
            }
            set
            {
                if (value != grade)
                {
                    grade = value;
                    OnPropertyChanged("Grade");
                }
            }
        }

        private DateOnly examDate;
        public DateOnly ExamDate
        {
            get
            {
                return examDate;
            }
            set
            {
                if (value != examDate)
                {
                    examDate = value;
                    OnPropertyChanged("ExamDate");
                }
            }
        }

        public Grade ToGrade()
        {
            return new Grade(student, subject, grade, examDate);
        }

        public GradeDTO()
        {
        }

        public GradeDTO(Grade g)
        {
            Id = g.id;
            student = g.student;    
            subject = g.subject;   
            grade = g.grade;    
            examDate = g.examDate;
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