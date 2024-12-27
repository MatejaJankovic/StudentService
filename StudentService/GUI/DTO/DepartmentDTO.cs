using StudentService.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI.DTO
{
    public class DepartmentDTO : INotifyPropertyChanged
    {
        private int _id;
        private string _depCode;
        private string _name;
        private int _headID;
        private Professor _head;

        public Professor Head
        {
            get
            {
                return _head;
            }
            set
            {
                if(value != _head)
                {
                    _head = value;
                    OnPropertyChanged(nameof(Head));
                }
            }
        }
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

        public string DepCode
        {
            get
            {
                return _depCode;
            }
            set
            {
                if(value != _depCode)
                {
                    _depCode = value;
                    OnPropertyChanged("DepCode");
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
                if(value != _name)
                {
                    _name = value;
                    OnPropertyChanged("Name");
                }
            }
        }

        public int HeadID
        {
            get
            {
                return _headID;
            }
            set
            {
                if( value != _headID)
                {
                    _headID = value;
                    OnPropertyChanged("HeadID");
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
        
        public Department ToDepartment()
        {
            return new Department(_depCode, _name, _headID);
        }
        public DepartmentDTO() {}

        public DepartmentDTO(Department department)
        {
            DepCode = department.departmentCode;
            Name = department.departmentName;
            HeadID = department.headOfTheDepartmentID;
            ID = department.id;
            Head = department.headOfTheDepartment;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
