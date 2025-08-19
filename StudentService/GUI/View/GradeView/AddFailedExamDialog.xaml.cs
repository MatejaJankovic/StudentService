using StudentService.Model;
using System.Collections.ObjectModel;
using System.Windows;

namespace GUI.View.StudentView
{
    public partial class AddFailedExamDialog : Window
    {
        public ObservableCollection<Subject> AvailableSubjects { get; set; }
        public Subject? SelectedSubject { get; set; }

        public AddFailedExamDialog(ObservableCollection<Subject> filteredSubjects)
        {
            InitializeComponent();
            AvailableSubjects = filteredSubjects;
            DataContext = this;
        }

        public Subject? GetSelectedSubject() => SelectedSubject;

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSubject == null)
            {
                MessageBox.Show("Morate izabrati predmet.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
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

    }
}
