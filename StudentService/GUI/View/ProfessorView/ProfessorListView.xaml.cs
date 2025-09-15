using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.ProfessorView
{
    public partial class ProfessorListView : Window
    {
        private readonly ProfessorController _profController;
        private readonly AddressController _addrController;
        private readonly DepartmentController _depController;
        private readonly SubjectController _subjectController;
        private readonly StudentController _studentController;

        public ObservableCollection<Professor> Professors { get; set; } = new();
        public Professor? SelectedProfessor { get; set; }

        public ProfessorListView(
            ProfessorController professorController,
            AddressController addressController,
            DepartmentController departmentController,
            SubjectController subjectController,
            StudentController studentController)
        {
            InitializeComponent();
            _profController = professorController;
            _addrController = addressController;
            _depController = departmentController;
            _subjectController = subjectController;
            DataContext = this;
            LoadAll();
            _studentController = studentController;
        }

        private void LoadAll()
        {
            Professors.Clear();
            foreach (var p in _profController.All())
                Professors.Add(p);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddProfessor(_profController, _addrController, _depController);
            win.Owner = this;
            if (win.ShowDialog() == true) LoadAll();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProfessor is null)
            {
                MessageBox.Show("Selektujte profesora.");
                return;
            }
            var win = new UpgradeProfessor(_profController, SelectedProfessor, _subjectController,  _studentController, _addrController);
            win.Owner = this;
            if (win.ShowDialog() == true) LoadAll();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProfessor is null)
            {
                MessageBox.Show("Selektujte profesora.");
                return;
            }
            if (MessageBox.Show("Obrisati selektovanog profesora?", "Potvrda",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var addrId = SelectedProfessor.Address?.Id;
                _profController.Remove(SelectedProfessor.Id);
                if (addrId.HasValue)
                {
                    // ako AddressController ima Remove
                    _addrController.Remove(addrId.Value);
                }
                LoadAll();
            }
        }

        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            var q = (SearchBox.Text ?? string.Empty).Trim().ToLower();
            var all = _profController.All();
            var filtered = string.IsNullOrWhiteSpace(q)
                ? all
                : all.Where(p =>
                      (p.Name ?? "").ToLower().Contains(q)
                   || (p.Surname ?? "").ToLower().Contains(q)
                   || (p.Email ?? "").ToLower().Contains(q))
                  .ToList();

            Professors.Clear();
            foreach (var p in filtered) Professors.Add(p);
        }
    }
}
