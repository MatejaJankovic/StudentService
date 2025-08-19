using StudentService.Controllers;
using StudentService.GUI.DTO;
using StudentService.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace GUI.View.StudentView
{
    public partial class UpdateStudent : Window, INotifyPropertyChanged
    {
        private readonly StudentController _studentController;
        private readonly AddressController _addressController;

        public StudentDTO Student { get; set; }
        public AddressDTO Address { get; set; }

        public UpdateStudent(Student selected,
                             StudentController studentController,
                             AddressController addressController)
        {
            InitializeComponent();
            DataContext = this;

            _studentController = studentController;
            _addressController = addressController;

            Student = new StudentDTO(selected);
            Address = new AddressDTO(selected.Address);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var studentErr = Student.IsValid;
            var addrErr = Address["AddressBinding"];

            if (!string.IsNullOrEmpty(studentErr) || !string.IsNullOrEmpty(addrErr))
            {
                MessageBox.Show($"{studentErr}\n{addrErr}", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var s = Student.ToStudent();
            var addr = Address.ToAddress();
            addr.Id = Address.Id;

            s.Address = _addressController.Update(addr);
            _studentController.Update(s);

            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
