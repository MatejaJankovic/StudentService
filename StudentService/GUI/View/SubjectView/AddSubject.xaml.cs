using System;
using System.Windows;
using System.Windows.Controls;
using GUI.DTO;
using StudentService.Controllers;

namespace GUI.View.SubjectView
{
    public partial class AddSubject : Window
    {
        private readonly SubjectController _subjectController;

        public SubjectDTO? Subject { get; set; }

        public AddSubject(SubjectController subjectController)
        {
            InitializeComponent();
            _subjectController = subjectController ?? throw new ArgumentNullException(nameof(subjectController));

            Subject = new SubjectDTO();
            DataContext = this;

            UpdateConfirm();
        }

        private void OnAnyChanged(object sender, RoutedEventArgs e) => UpdateConfirm();

        private void UpdateConfirm()
        {
            var confirm = FindName("Confirm") as Button;
            if (confirm == null) return;

            confirm.IsEnabled = string.IsNullOrEmpty(Subject?.IsValid);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (Subject == null)
            {
                MessageBox.Show("Unexpected null data.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!string.IsNullOrEmpty(Subject.IsValid))
            {
                MessageBox.Show(Subject.IsValid, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _subjectController.Add(Subject.ToSubject());
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
