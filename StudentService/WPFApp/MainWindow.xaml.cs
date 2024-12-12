using StudentService.DAO;
using WPFApp.View;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPFApp.DTO;
using System.ComponentModel;

namespace WPFApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DepartmentDAO _departmentsDAO;
        private ProfessorDAO _professorsDAO;
        private StudentDAO _studentsDAO;
        private SubjectDAO _subjectsDAO;

        public MainWindow()
        {
            InitializeComponent();
            _departmentsDAO = new DepartmentDAO();
            _professorsDAO = new ProfessorDAO();
            _studentsDAO = new StudentDAO();
            _subjectsDAO = new SubjectDAO();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddDepartment addDepartment = new AddDepartment(_departmentsDAO);
            addDepartment.Show();
            AddProfessor addProfessor = new AddProfessor(_professorsDAO);
            addProfessor.Show();
            AddStudent addStudent = new AddStudent(_studentsDAO);
            addStudent.Show();
            AddSubject addSubject = new AddSubject(_subjectsDAO);
            addSubject.Show();
        }
    }
}
