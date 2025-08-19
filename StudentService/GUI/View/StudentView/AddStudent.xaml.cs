using StudentService.Controllers;
using StudentService.GUI.DTO;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace GUI.View.StudentView
{
    public partial class AddStudent : Window, INotifyPropertyChanged
    {
        private readonly StudentController _studentController;
        private readonly AddressController _addressController;

        public StudentDTO Student { get; set; }
        public AddressDTO Address { get; set; }

        public AddStudent(StudentController studentController, AddressController addressController)
        {
            InitializeComponent();
            DataContext = this;

            _studentController = studentController;
            _addressController = addressController;

            Student = new StudentDTO();
            Address = new AddressDTO();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var studentErr = Student.IsValid;
            var addrErr = Address["AddressBinding"];

            if (!string.IsNullOrEmpty(studentErr) || !string.IsNullOrEmpty(addrErr))
            {
                MessageBox.Show($"{studentErr}\n{addrErr}", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var address = _addressController.Add(Address.ToAddress());
            var s = Student.ToStudent();
            s.Address = address;

            _studentController.Add(s);

            DialogResult = true; 
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void OnAnyTextChanged(object sender, EventArgs e)
        {
            ConfirmBtn.IsEnabled =
                !string.IsNullOrWhiteSpace(TB1.Text) &&
                !string.IsNullOrWhiteSpace(TB2.Text) &&
                !string.IsNullOrWhiteSpace(TB3.Text) &&
                !string.IsNullOrWhiteSpace(TB4.Text) &&
                !string.IsNullOrWhiteSpace(TB5.Text) &&
                !string.IsNullOrWhiteSpace(TB6.Text) &&
                !string.IsNullOrWhiteSpace(TB7.Text);
        }
    }
}
