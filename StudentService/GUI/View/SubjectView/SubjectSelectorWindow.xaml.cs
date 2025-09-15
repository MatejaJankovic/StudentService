using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using StudentService.Model;      // Change this namespace if your Subject/Professor models are found elsewhere

namespace GUI.View.SubjectView
{
    public partial class SubjectSelectorWindow : Window
    {
        public ObservableCollection<Subject> Subjects { get; set; }
        public Subject SelectedSubject { get; set; }

        private readonly Professor _currentProfessor;

        /// <summary>
        /// Creates a subject selector window with the list of all subjects and the current professor.
        /// Only subjects not already assigned to this professor are shown.
        /// </summary>
        public SubjectSelectorWindow(ObservableCollection<Subject> allSubjects, Professor professor)
        {
            InitializeComponent();
            DataContext = this;

            _currentProfessor = professor;

            // Only subjects this professor does not already teach and that have no assigned professor
            var availableSubjects = allSubjects.Where(
                s => s.Professor == null || s.Professor.Id != professor.Id
            ).ToList();
            Subjects = new ObservableCollection<Subject>(availableSubjects);
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectDataGrid.SelectedItem is Subject subject)
            {
                SelectedSubject = subject;
                SelectedSubject.Professor = _currentProfessor;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Molimo vas da izaberete predmet iz liste.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}