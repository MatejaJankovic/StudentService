using System.Collections.Generic;
using System.Linq;
using System.Windows;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.DepartmentView
{
    public partial class EditDepartment : Window
    {
        private readonly DepartmentController _departmentController;
        private readonly ProfessorController _professorController; // (nije obavezno, ali ostavljeno radi konzistentnosti)

        private Department _department;
        private List<Professor> _professors = new();
        private List<Subject> _subjects = new();

        public EditDepartment(Department department,
                              DepartmentController departmentController,
                              ProfessorController professorController)
        {
            InitializeComponent();

            _department = department;
            _departmentController = departmentController;
            _professorController = professorController;

            // Naziv je samo prikaz (TextBox u XAML: IsReadOnly=True)
            DepartmentNameTb.Text = _department.DepartmentName;

            LoadProfessors();
            LoadSubjects();
        }

        private void LoadProfessors()
        {
            _professors = _departmentController
                .GetProfessorsForDepartment(_department.Id)
                .ToList();
            ProfessorsGrid.ItemsSource = _professors;
        }

        private void LoadSubjects()
        {
            _subjects = _departmentController
                .GetSubjectsForDepartment(_department.Id)
                .ToList();
            SubjectsGrid.ItemsSource = _subjects;
        }

        // Klik na "Postavi za šefa katedre" – upisuje ODMAH u CSV/TXT
        private void SetBoss_Click(object sender, RoutedEventArgs e)
        {
            if (ProfessorsGrid.SelectedItem is not Professor prof)
            {
                MessageBox.Show("Izaberite profesora iz liste.", "Upozorenje",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var (ok, error, savedAt) = _departmentController.SetDepartmentBoss(_department.Id, prof.Id);
            if (!ok)
            {
                MessageBox.Show(error, "Nije moguće postaviti šefa",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

        }

        // "Sačuvaj" sada samo zatvara dijalog;
        // MainWindow posle ShowDialog() poziva LoadAll() i gridi se osvežavaju.
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
