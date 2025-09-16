using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using StudentService.Model;

namespace GUI.View.SubjectView
{
    public partial class ProfessorSelectorWindow : Window, INotifyPropertyChanged
    {
        public ObservableCollection<Professor> Professors { get; set; }
        private Professor? _selectedProfessor;
        public Professor? SelectedProfessor
        {
            get => _selectedProfessor;
            set { _selectedProfessor = value; OnPropertyChanged(); }
        }

        public ProfessorSelectorWindow(System.Collections.Generic.IEnumerable<Professor> professors)
        {
            InitializeComponent();
            DataContext = this;
            Professors = new ObservableCollection<Professor>(professors);
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProfessor == null)
            {
                MessageBox.Show("Molimo izaberite profesora iz liste.");
                return;
            }
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
