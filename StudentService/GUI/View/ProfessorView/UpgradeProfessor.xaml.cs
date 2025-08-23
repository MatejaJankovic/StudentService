using System;
using System.Windows;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.ProfessorView
{
    public partial class UpgradeProfessor : Window
    {
        private readonly ProfessorController _profController;
        private readonly AddressController _addrController;
        private readonly DepartmentController _depController;
        private readonly Professor _original;

        public UpgradeProfessor(ProfessorController profController, AddressController addrController, DepartmentController depController, Professor original)
        {
            InitializeComponent();
            _profController = profController;
            _addrController = addrController;
            _depController = depController;
            _original = original;

            CmbDepartment.ItemsSource = _depController.All();

            // populate
            TxtName.Text = _original.Name;
            TxtSurname.Text = _original.Surname;
            TxtDob.Text = _original.DateOfBirth.ToString("yyyy-MM-dd");
            TxtStreet.Text = _original.Address?.Street ?? "";
            TxtNumber.Text = _original.Address?.Number ?? "";
            TxtCity.Text = _original.Address?.City ?? "";
            TxtCountry.Text = _original.Address?.Country ?? "";
            TxtPhone.Text = _original.PhoneNumber ?? "";
            TxtEmail.Text = _original.Email ?? "";
            TxtSsn.Text = _original.SocSecNum ?? "";
            TxtTitle.Text = _original.Title ?? "";
            TxtYears.Text = (_original.YearsOfService).ToString();
            CmbDepartment.SelectedItem = _original.Department;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dob = DateOnly.ParseExact(TxtDob.Text.Trim(), "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

                // update or create address
                var addr = _original.Address ?? new Address();
                addr.Street = TxtStreet.Text ?? string.Empty;
                addr.Number = TxtNumber.Text ?? string.Empty;
                addr.City = TxtCity.Text ?? string.Empty;
                addr.Country = TxtCountry.Text ?? string.Empty;

                if (addr.Id == 0) addr = _addrController.Add(addr);
                else _addrController.Update(addr);

                var updated = new Professor(
                    TxtSurname.Text.Trim(),
                    TxtName.Text.Trim(),
                    dob,
                    addr,
                    TxtPhone.Text?.Trim() ?? string.Empty,
                    TxtEmail.Text?.Trim() ?? string.Empty,
                    TxtSsn.Text?.Trim() ?? string.Empty,
                    TxtTitle.Text?.Trim() ?? string.Empty,
                    int.TryParse(TxtYears.Text, out var years) ? years : 0
                )
                {
                    Id = _original.Id,
                    Department = CmbDepartment.SelectedItem as Department
                };

                _profController.Update(updated);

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
