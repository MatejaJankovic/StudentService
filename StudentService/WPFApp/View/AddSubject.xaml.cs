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
    public partial class AddSubject : Window
    {
        public SubjectDTO SubjectDto { get; set; }

        private SubjectDAO _subjectsDAO;

        public AddSubject(SubjectDAO subjectDAO)
        {
            InitializeComponent();
            DataContext = this;
            SubjectDto = new SubjectDTO();
            _subjectsDAO = subjectDAO;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            _subjectsDAO.AddSubject(SubjectDto.ToSubject());
            Close();
        }
    }
}