using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.DepartmentView
{
    public partial class DepartmentView : Window
    {
        private readonly DepartmentController _depController;
        private readonly ProfessorController _profController;

        public ObservableCollection<DepartmentRow> Departments { get; set; } = new();
        public DepartmentRow? SelectedDepartment { get; set; }

        public DepartmentView(DepartmentController depController, ProfessorController profController)
        {
            InitializeComponent();
            _depController = depController;
            _profController = profController;
            DataContext = this;
            LoadAll();
        }

        private void LoadAll()
        {
            Departments.Clear();
            foreach (var d in _depController.All())
            {
                Departments.Add(new DepartmentRow(d));
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddDepartment(_depController);
            win.Owner = this;
            if (win.ShowDialog() == true) LoadAll();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDepartment is null)
            {
                MessageBox.Show("Selektujte katedru.");
                return;
            }
            var win = new UpgradeDepartment(_depController, SelectedDepartment.Source);
            win.Owner = this;
            if (win.ShowDialog() == true) LoadAll();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDepartment is null)
            {
                MessageBox.Show("Selektujte katedru.");
                return;
            }
            if (MessageBox.Show("Obrisati selektovanu katedru?", "Potvrda",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _depController.Remove(SelectedDepartment.Source.Id);
                LoadAll();
            }
        }

        private void SetBoss_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDepartment is null)
            {
                MessageBox.Show("Selektujte katedru.");
                return;
            }
            var allProfessors = _profController.All();
            var win = new SetDepartmentBoss(_depController, SelectedDepartment.Source, allProfessors);
            win.Owner = this;
            if (win.ShowDialog() == true) LoadAll();
        }
    }

    public class DepartmentRow
    {
        public Department Source { get; }
        public int Id => Source.Id;
        public string DepartmentID => Source.DepartmentID ?? "";
        public string DepartmentName => Source.DepartmentName ?? "";
        public string BossDisplay => Source.DepartmentBoss is null
            ? "(nema)"
            : $"{Source.DepartmentBoss.Name} {Source.DepartmentBoss.Surname}";

        public DepartmentRow(Department source) { Source = source; }
    }
}
