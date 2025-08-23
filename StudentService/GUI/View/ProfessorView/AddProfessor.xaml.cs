using System;
using System.Linq;
using System.Windows;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.ProfessorView
{
    public partial class AddProfessor : Window
    {
        private readonly ProfessorController _profController;
        private readonly AddressController _addrController;
        private readonly DepartmentController _depController;

        public AddProfessor(ProfessorController profController, AddressController addrController, DepartmentController depController)
        {
            InitializeComponent();
            _profController = profController;
            _addrController = addrController;
            _depController = depController;

            // load departments
            CmbDepartment.ItemsSource = _depController.All();
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtName.Text) ||
                    string.IsNullOrWhiteSpace(TxtSurname.Text) ||
                    string.IsNullOrWhiteSpace(TxtDob.Text) ||
                    string.IsNullOrWhiteSpace(TxtEmail.Text))
                {
                    MessageBox.Show("Popunite obavezna polja (ime, prezime, datum rođenja, e-mail).");
                    return;
                }

                var dob = DateOnly.ParseExact(TxtDob.Text.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                var addr = new Address
                {
                    Street = TxtStreet.Text ?? string.Empty,
                    Number = TxtNumber.Text ?? string.Empty,
                    City = TxtCity.Text ?? string.Empty,
                    Country = TxtCountry.Text ?? string.Empty
                };

                // persist address if AddressController has Add
                addr = _addrController.Add(addr);

                var prof = new Professor(
                    TxtSurname.Text.Trim(),
                    TxtName.Text.Trim(),
                    dob,
                    addr,
                    TxtPhone.Text?.Trim() ?? string.Empty,
                    TxtEmail.Text?.Trim() ?? string.Empty,
                    TxtSsn.Text?.Trim() ?? string.Empty,
                    TxtTitle.Text?.Trim() ?? string.Empty,
                    int.TryParse(TxtYears.Text, out var years) ? years : 0
                );

                // optional: set department
                var dep = CmbDepartment.SelectedItem as Department;
                prof.Department = dep;

                _profController.Add(prof);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
