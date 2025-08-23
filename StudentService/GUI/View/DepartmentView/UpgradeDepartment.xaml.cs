using System.Windows;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.DepartmentView
{
    public partial class UpgradeDepartment : Window
    {
        private readonly DepartmentController _depController;
        private readonly Department _original;

        public UpgradeDepartment(DepartmentController depController, Department original)
        {
            InitializeComponent();
            _depController = depController;
            _original = original;

            TxtCode.Text = _original.DepartmentID ?? "";
            TxtName.Text = _original.DepartmentName ?? "";
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCode.Text) || string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Popunite šifru i naziv katedre.");
                return;
            }

            var updated = new Department(TxtCode.Text.Trim(), TxtName.Text.Trim())
            {
                Id = _original.Id,
                DepartmentBoss = _original.DepartmentBoss,
                professors = _original.professors
            };

            _depController.Update(updated);
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
