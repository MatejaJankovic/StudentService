using StudentService.Controllers;
using StudentService.GUI.DTO;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace GUI.View.SubjectView
{
    public partial class AddSubject : Window, INotifyPropertyChanged
    {
        private readonly SubjectController _subjectController;

        public SubjectDTO Subject { get; set; }

        public AddSubject(SubjectController subjectController)
        {
            InitializeComponent();
            DataContext = this;

            _subjectController = subjectController;
            Subject = new SubjectDTO();
        }

        private void OnAnyChanged(object sender, EventArgs e)
        {
            ConfirmBtn.IsEnabled =
                !string.IsNullOrWhiteSpace(TbCode.Text) &&
                !string.IsNullOrWhiteSpace(TbName.Text) &&
                !string.IsNullOrWhiteSpace(TbEspb.Text) &&
                CbSem.SelectedIndex >= 0 &&
                CbYear.SelectedIndex >= 0;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(Subject.IsValid))
            {
                MessageBox.Show(Subject.IsValid, "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var s = Subject.ToSubject();
            _subjectController.Add(s);
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
