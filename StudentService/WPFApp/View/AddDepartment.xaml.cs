using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using WPFApp.DTO;
using StudentService.Model.DAO;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for AddNewVehicle.xaml
    /// </summary>
    public partial class AddDepartment : Window
    {
        public DepartmentDTO DepartmentDto { get; set; }

        private DepartmentDAO _departmentsDAO;

        public AddDepartment(DepartmentDAO departmentDAO)
        {
            InitializeComponent();
            DataContext = this;
            DepartmentDto = new DepartmentDTO();
            _departmentsDAO = departmentDAO;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            _departmentsDAO.AddDepartment(DepartmentDto.ToDepartment());
            Close();
        }
    }
}