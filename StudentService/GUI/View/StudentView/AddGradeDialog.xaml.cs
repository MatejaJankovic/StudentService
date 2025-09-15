using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using StudentService.Model; // Adapt this if your Subject model is elsewhere

namespace GUI.View.StudentView
{
    public partial class AddGradeDialog : Window, INotifyPropertyChanged
    {
        private int? _selectedGrade;
        private DateTime? _examDate;

        public List<int> GradeOptions { get; } = new List<int> { 6, 7, 8, 9, 10 };

        public Subject SelectedSubject { get; set; }

        public int? SelectedGrade
        {
            get => _selectedGrade;
            set { _selectedGrade = value; OnPropertyChanged(); }
        }

        public DateTime? ExamDate
        {
            get => _examDate;
            set { _examDate = value; OnPropertyChanged(); }
        }

        public bool Confirmed { get; private set; } = false;

        public AddGradeDialog(Subject subject)
        {
            InitializeComponent();
            DataContext = this;
            SelectedSubject = subject;
            SelectedGrade = null;
            ExamDate = null;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGrade.HasValue && ExamDate.HasValue)
            {
                Confirmed = true;
                this.DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Please select a grade (6-10) and enter an exam date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Confirmed = false;
            DialogResult = false;
            Close();
        }

        public int GetGradeValue() => SelectedGrade ?? 0;
        public DateOnly? GetExamDate() => ExamDate.HasValue ? DateOnly.FromDateTime(ExamDate.Value) : null;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}