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

        public StudentDTO Student { get; set; }
        public AddressDTO Address { get; set; }

        public AddStudent(StudentController studentController, AddressController addressController)
        {
            InitializeComponent();

            _studentController = studentController ?? throw new ArgumentNullException(nameof(studentController));
            _addressController = addressController ?? throw new ArgumentNullException(nameof(addressController));

            Student = new StudentDTO();
            Address = new AddressDTO();

            DataContext = this;

            // inicijalni enable
            Loaded += (_, __) => UpdateConfirm();
        }

        private void OnAnyTextChanged(object sender, RoutedEventArgs e) => UpdateConfirm();

        private void UpdateConfirm()
        {
            if (Confirm == null) return;

            bool studentOk = string.IsNullOrEmpty(Student?.IsValid);
            bool addressOk = string.IsNullOrEmpty(Address?.IsValid);

            Confirm.IsEnabled = studentOk && addressOk;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(Student.IsValid) || !string.IsNullOrEmpty(Address.IsValid))
            {
                var sErr = string.IsNullOrEmpty(Student.IsValid) ? "" : Student.IsValid + "\n";
                var aErr = string.IsNullOrEmpty(Address.IsValid) ? "" : Address.IsValid;
                MessageBox.Show(sErr + aErr, "Proverite unos", MessageBoxButton.OK, MessageBoxImage.Warning);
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
