using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using GUI.DTO;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.SubjectView
{
    public partial class UpdateSubject : Window, INotifyPropertyChanged
    {
        private readonly SubjectController _subjectController;

        public SubjectDTO Subject { get; set; }

        public UpdateSubject(Subject selected, SubjectController subjectController)
        {
            InitializeComponent();
            _subjectController = subjectController;
            Subject = new SubjectDTO(selected);
            DataContext = this;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var err = Subject.IsValid;
            if (!string.IsNullOrWhiteSpace(err))
            {
                MessageBox.Show(err, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var s = Subject.ToSubject();
            _subjectController.Update(s);
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
