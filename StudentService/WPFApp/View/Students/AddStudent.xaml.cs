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
using WPFApp.DTO;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using StudentService.Model.DAO;

namespace WPFApp.View
{
    /// <summary>
    /// Interaction logic for AddNewVehicle.xaml
    /// </summary>
    public partial class AddStudent : Window
    {
        public StudentDTO StudentDto { get; set; }

        private StudentDAO _studentsDAO;

        public AddStudent(StudentDAO studentDAO)
        {
            InitializeComponent();
            DataContext = this;
            StudentDto = new StudentDTO();
            _studentsDAO = studentDAO;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            _studentsDAO.AddStudent(StudentDto.ToStudent());
            Close();
        }
    }
}