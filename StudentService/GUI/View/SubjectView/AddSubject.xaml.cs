using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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

            Loaded += (_, __) => UpdateConfirm();
        }

        private void OnAnyChanged(object sender, RoutedEventArgs e) => UpdateConfirm();

        private void UpdateConfirm()
        {
            if (Confirm == null) return;
            Confirm.IsEnabled = string.IsNullOrEmpty(Subject?.IsValid);
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (Subject == null) return;

            var err = Subject.IsValid;
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _subjectController.Add(Subject.ToSubject());
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        // samo cifre u ESPB
        private static readonly Regex OnlyDigitsRegex = new(@"^\d+$");
        private void OnlyDigits(object sender, TextCompositionEventArgs e)
            => e.Handled = !OnlyDigitsRegex.IsMatch(e.Text);
    }
}
