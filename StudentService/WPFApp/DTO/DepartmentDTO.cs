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
    public class DepartmentDTO : INotifyPropertyChanged
    {
        public int DepartmentID { get; set; }

        private string departmentName;
        public string DepartmentName
        {
            get
            {
                return departmentName;
            }
            set
            {
                if (value != departmentName)
                {
                    departmentName = value;
                    OnPropertyChanged("DepartmentName");
                }
            }
        }

        private string headOfTheDepartment;
        public string HeadOfTheDepartment
        {
            get
            {
                return headOfTheDepartment;
            }
            set
            {
                if (value != headOfTheDepartment)
                {
                    headOfTheDepartment = value;
                    OnPropertyChanged("HeadOfTheDepartment");
                }
            }
        }
        private List<int> professors;
        public List<int> Professors
        {
            get
            {
                return professors;
            }
            set
            {
                if (value != professors)
                {
                    professors = value;
                    OnPropertyChanged("Professors");
                }
            }
        }

        public Department ToDepartment()
        {
            return new Department(departmentName, headOfTheDepartment, professors);
        }

        public DepartmentDTO()
        {
        }

        public DepartmentDTO(Department d)
        {
            DepartmentID = d.departmentID;
            DepartmentName = d.departmentName;  
            HeadOfTheDepartment = d.headOfTheDepartment;
            Professors = d.professors; 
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
