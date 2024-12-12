using StudentService.DAO;
using WPFApp.View;
using StudentService.Observer;
using StudentService.Model;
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
using System.Collections.ObjectModel;

namespace WPFApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, IObserver
    {
        public ObservableCollection<DepartmentDTO> Departments { get; set; }
        public DepartmentDTO? SelectedDepartment { get; set; }
        private DepartmentDAO _departmentsDAO { get; set; }


        public ObservableCollection<ProfessorDTO> Professors { get; set; }
        public ProfessorDTO? SelectedProfessor { get; set; }
        private ProfessorDAO _professorsDAO { get; set; }

        public ObservableCollection<StudentDTO> Students { get; set; }
        public StudentDTO? SelectedStudent { get; set; }
        private StudentDAO _studentsDAO { get; set; }

        public ObservableCollection<SubjectDTO> Subjects { get; set; }
        public SubjectDTO? SelectedSubject { get; set; }
        private SubjectDAO _subjectsDAO { get; set; }


        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            Departments = new ObservableCollection<DepartmentDTO>();
            _departmentsDAO = new DepartmentDAO();
            _departmentsDAO.DepartmentSubjectO.Subscribe(this);

            Professors = new ObservableCollection<ProfessorDTO>();
            _professorsDAO = new ProfessorDAO();
            _professorsDAO.ProfessorSubjectO.Subscribe(this);

            Students = new ObservableCollection<StudentDTO>();
            _studentsDAO = new StudentDAO();
            _studentsDAO.StudentSubjectO.Subscribe(this);

            Subjects = new ObservableCollection<SubjectDTO>();
            _subjectsDAO = new SubjectDAO();
            _subjectsDAO.SubjectSubjectO.Subscribe(this);

            Update();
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

        public void Update()
        {
            Students.Clear();
            foreach (Student student in _studentsDAO.GetAllStudents()) Students.Add(new StudentDTO(student));

            Professors.Clear();
            foreach (Professor professor in _professorsDAO.GetAllProfessors()) Professors.Add(new ProfessorDTO(professor));

            Departments.Clear();
            foreach (Department department in _departmentsDAO.GetAllDepartments()) Departments.Add(new DepartmentDTO(department));

            Subjects.Clear();
            foreach (Subject subject in _subjectsDAO.GetAllSubjects()) Subjects.Add(new SubjectDTO(subject));
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDepartment == null)
            {
                MessageBox.Show("Please choose a department to delete!");
            }
            else
            {
                _departmentsDAO.RemoveDepartment(SelectedDepartment.DepartmentID);
            }

            if (SelectedProfessor == null)
            {
                MessageBox.Show("Please choose a professor to delete!");
            }
            else
            {
                _professorsDAO.RemoveProfessor(SelectedProfessor.Id);
            }

            if (SelectedStudent == null)
            {
                MessageBox.Show("Please choose a student to delete!");
            }
            else
            {
                _studentsDAO.RemoveStudent(SelectedStudent.Id);
            }

            if (SelectedSubject == null)
            {
                MessageBox.Show("Please choose a subject to delete!");
            }
            else
            {
                _subjectsDAO.RemoveSubject(SelectedSubject.SubjectID);
            }
        }
    }
}
