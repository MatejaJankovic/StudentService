using StudentService.Controllers;
using StudentService.Model;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace GUI.View.StudentView
{
    public partial class StudentListView : Window
    {
        private readonly StudentController _studentController;
        private readonly AddressController _addressController;
        private readonly GradeController _gradeController;
        private readonly FailedExamController _failedExamController;
        private readonly SubjectController _subjectController;

        public ObservableCollection<Student> Students { get; set; } = new();
        public Student? SelectedStudent { get; set; }

        public StudentListView(
            StudentController studentController,
            AddressController addressController,
            GradeController gradeController,
            FailedExamController failedExamController,
            SubjectController subjectController)
        {
            InitializeComponent();
            DataContext = this;

            _studentController = studentController;
            _addressController = addressController;
            _gradeController = gradeController;
            _failedExamController = failedExamController;
            _subjectController = subjectController;

            LoadAll();
        }

        private void LoadAll()
        {
            Students.Clear();
            foreach (var s in _studentController.All())
                Students.Add(s);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddStudent(_studentController, _addressController);
            var ok = win.ShowDialog();
            if (ok == true) LoadAll();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStudent == null)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            var win = new UpdateStudent(
                SelectedStudent,
                _studentController,
                _addressController,
                _gradeController,
                _failedExamController,
                _subjectController);

            var ok = win.ShowDialog();
            if (ok == true) LoadAll();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStudent == null)
            {
                MessageBox.Show("Select a student first.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Delete student {SelectedStudent.Name} {SelectedStudent.Surname}?",
                "Confirm",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            var grades = _gradeController.All().Where(g => g.Student.Id == SelectedStudent.Id).ToList();
            foreach (var g in grades) _gradeController.Remove(g.Id);

            var failed = _failedExamController.All().Where(f => f.Student.Id == SelectedStudent.Id).ToList();
            foreach (var f in failed) _failedExamController.Remove(f.Id);

            var addrId = SelectedStudent.Address?.Id;

            _studentController.Remove(SelectedStudent.Id);

            if (addrId.HasValue)
                _addressController.Remove(addrId.Value);

            LoadAll();
        }

        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            var q = (SearchBox.Text ?? "").Trim().ToLower();
            var list = string.IsNullOrWhiteSpace(q)
                ? _studentController.All()
                : _studentController.All().Where(s =>
                        (s.Surname?.ToLower().Contains(q) ?? false) ||
                        (s.Name?.ToLower().Contains(q) ?? false))
                  .ToList();

            Students.Clear();
            foreach (var s in list) Students.Add(s);
        }
    }
}
