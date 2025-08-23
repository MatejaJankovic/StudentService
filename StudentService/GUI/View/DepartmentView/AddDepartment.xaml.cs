using System.Windows;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.DepartmentView
{
    public partial class AddDepartment : Window
    {
        private readonly DepartmentController _depController;

        public AddDepartment(DepartmentController depController)
        {
            InitializeComponent();
            _depController = depController;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCode.Text) || string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Popunite šifru i naziv katedre.");
                return;
            }

            var dep = new Department(TxtCode.Text.Trim(), TxtName.Text.Trim());
            _depController.Add(dep);
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
