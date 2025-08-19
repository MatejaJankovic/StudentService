using StudentService.Controllers;
using StudentService.GUI.DTO;
using StudentService.Model;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace GUI.View.SubjectView
{
    public partial class UpdateSubject : Window, INotifyPropertyChanged
    {
        private readonly SubjectController _subjectController;

        public SubjectDTO Subject { get; set; }

        public UpdateSubject(Subject selected, SubjectController subjectController)
        {
            InitializeComponent();
            DataContext = this;

            _subjectController = subjectController;
            Subject = new SubjectDTO(selected);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(Subject.IsValid))
            {
                MessageBox.Show(Subject.IsValid, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var s = Subject.ToSubject();
            _subjectController.Update(s);
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
