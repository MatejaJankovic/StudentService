using System.Collections.Generic;
using System.Linq;
using System.Windows;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.DepartmentView
{
    public partial class SetDepartmentBoss : Window
    {
        private readonly DepartmentController _depController;
        private readonly Department _department;
        private readonly List<Professor> _allProfessors;

        public SetDepartmentBoss(DepartmentController depController, Department department, List<Professor> allProfessors)
        {
            InitializeComponent();
            _depController = depController;
            _department = department;
            _allProfessors = allProfessors;

            LoadCandidates();
        }

        private void LoadCandidates()
        {
            // profesori koji su na toj katedri
            var onDept = _department.professors ?? new List<Professor>();

            // uslovi: zvanje redovni ili vanredni, i >= 5 godina staža
            bool IsEligible(Professor p)
            {
                var title = (p.Title ?? "").ToLower();
                var titleOk = title.Contains("redovni") || title.Contains("vanredni");
                return titleOk && p.YearsOfService >= 5;
            }

            var eligible = onDept.Where(IsEligible)
                                 .Select(p => new ProfRow(p))
                                 .ToList();

            ListProfessors.ItemsSource = eligible;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (ListProfessors.SelectedItem is not ProfRow row)
            {
                MessageBox.Show("Selektujte profesora.");
                return;
            }

            _department.DepartmentBoss = row.Source;
            _depController.Update(_department);
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }

    public class ProfRow
    {
        public Professor Source { get; }
        public string Display => $"{Source.Name} {Source.Surname} — {Source.Title}, {Source.YearsOfService} god.";

        public ProfRow(Professor p) { Source = p; }
    }
}
