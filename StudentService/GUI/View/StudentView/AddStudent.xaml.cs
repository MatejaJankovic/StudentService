using System;
using System.Windows;
using System.Windows.Controls;
using GUI.DTO;
using StudentService.Controllers;

namespace GUI.View.StudentView
{
    public partial class AddStudent : Window
    {
        private readonly StudentController _studentController;
        private readonly AddressController _addressController;

        public StudentDTO? Student { get; set; }
        public AddressDTO? Address { get; set; }

        public AddStudent(StudentController studentController, AddressController addressController)
        {
            InitializeComponent();

            _studentController = studentController ?? throw new ArgumentNullException(nameof(studentController));
            _addressController = addressController ?? throw new ArgumentNullException(nameof(addressController));

            Student = new StudentDTO();
            Address = new AddressDTO();

            DataContext = this;
            UpdateConfirm();
        }

        private void OnAnyTextChanged(object sender, RoutedEventArgs e) => UpdateConfirm();

        private void UpdateConfirm()
        {
            var confirm = FindName("Confirm") as Button;
            if (confirm == null) return;

            var studentOk = string.IsNullOrEmpty(Student?.IsValid);
            var addressOk = string.IsNullOrEmpty(Address?.IsValid);
            confirm.IsEnabled = studentOk && addressOk;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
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

            var addr = _addressController.Add(Address.ToAddress());
            var s = Student.ToStudent();
            s.Address = addr;

            _studentController.Add(s);
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
