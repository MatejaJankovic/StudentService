using StudentService.Controllers;
using StudentService.Model;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;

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

            _studentController = studentController;
            _addressController = addressController;
            _gradeController = gradeController;
            _failedExamController = failedExamController;
            _subjectController = subjectController;

            DataContext = this;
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
                _studentController,
                _addressController,
                SelectedStudent,             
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

            if (MessageBox.Show("Are you sure you want to delete the selected student?",
                                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {

                var addressId = SelectedStudent.Address?.Id;

                _studentController.Remove(SelectedStudent.Id);

                if (addressId.HasValue)
                {
                    _addressController.Remove(addressId.Value);
                }

                LoadAll();
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var query = (SearchBox?.Text ?? string.Empty).Trim().ToLower();

            var all = _studentController.All();
            var filtered = string.IsNullOrWhiteSpace(query)
                ? all
                : all.Where(s =>
                        (s.Name ?? "").ToLower().Contains(query) ||
                        (s.Surname ?? "").ToLower().Contains(query) ||
                        (s.Index?.ToString() ?? "").ToLower().Contains(query))
                     .ToList();

            Students.Clear();
            foreach (var s in filtered)
                Students.Add(s);
        }
        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchBox.Text))
                LoadAll();
        }
    }
}
