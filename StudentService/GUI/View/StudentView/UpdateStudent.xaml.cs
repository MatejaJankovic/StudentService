using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using GUI.DTO;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.StudentView
{
    public partial class UpdateStudent : Window
    {
        private readonly StudentController _studentController;
        private readonly AddressController _addressController;
        private readonly GradeController? _gradeController;
        private readonly FailedExamController? _failedExamController;
        private readonly SubjectController? _subjectController;

        public StudentDTO? Student { get; set; }
        public AddressDTO? Address { get; set; }

        public UpdateStudent(StudentController studentController, AddressController addressController, Student model)
        {
            InitializeComponent();

            _studentController = studentController ?? throw new ArgumentNullException(nameof(studentController));
            _addressController = addressController ?? throw new ArgumentNullException(nameof(addressController));

            if (model == null) throw new ArgumentNullException(nameof(model));

            Student = new StudentDTO(model);
            Address = new AddressDTO(model.Address ?? new Address());

            Student.PassedExams ??= new ObservableCollection<Grade>();
            Student.FailedExams ??= new ObservableCollection<FailedExam>();

            DataContext = this;
            UpdateConfirm();
        }

        public UpdateStudent(
            StudentController studentController,
            AddressController addressController,
            Student model,
            GradeController gradeController,
            FailedExamController failedExamController,
            SubjectController subjectController)
            : this(studentController, addressController, model)
        {
            _gradeController = gradeController;
            _failedExamController = failedExamController;
            _subjectController = subjectController;
        }

        private void OnAnyChanged(object sender, RoutedEventArgs e) => UpdateConfirm();

        private void UpdateConfirm()
        {
            var confirm = FindName("Confirm") as Button;
            if (confirm == null) return;

            var okStudent = string.IsNullOrEmpty(Student?.IsValid);
            var okAddress = string.IsNullOrEmpty(Address?.IsValid);
            confirm.IsEnabled = okStudent && okAddress;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Student == null || Address == null)
            {
                MessageBox.Show("Unexpected null data.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!string.IsNullOrEmpty(Student.IsValid) || !string.IsNullOrEmpty(Address.IsValid))
            {
                MessageBox.Show($"{Student.IsValid}\n{Address.IsValid}", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var updated = Student.ToStudent();
                var addr = Address.ToAddress();
                addr.Id = Address.Id;

                var savedAddr = _addressController.Update(addr) ?? addr;
                updated.Address = savedAddr;

                _studentController.Update(updated);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed.\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
