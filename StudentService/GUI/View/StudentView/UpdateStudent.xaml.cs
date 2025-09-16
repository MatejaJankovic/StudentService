using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using GUI.DTO;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.StudentView
{
    public partial class UpdateStudent : Window, INotifyPropertyChanged
    {
        private readonly StudentController _studentController;
        private readonly AddressController _addressController;
        private readonly GradeController _gradeController;
        private readonly FailedExamController _failedExamController;
        private readonly SubjectController _subjectController;

        public StudentDTO Student { get; set; }
        public AddressDTO Address { get; set; }
        public ObservableCollection<Grade> GradesForStudent { get; set; }
        public ObservableCollection<FailedExam> FailedExams { get; set; }

        public Grade SelectedGrade
        {
            get => _selectedGrade;
            set { _selectedGrade = value; OnPropertyChanged(); }
        }
        private Grade _selectedGrade;

        public FailedExam SelectedFailedExam
        {
            get => _selectedFailedExam;
            set { _selectedFailedExam = value; OnPropertyChanged(); }
        }
        private FailedExam _selectedFailedExam;

        public double AverageGrade
        {
            get => _averageGrade;
            set { _averageGrade = value; OnPropertyChanged(); }
        }
        private double _averageGrade;

        public int TotalEspb
        {
            get => _totalEspb;
            set { _totalEspb = value; OnPropertyChanged(); }
        }
        private int _totalEspb;

        public UpdateStudent(
            StudentController studentController,
            AddressController addressController,
            Student model,
            GradeController gradeController,
            FailedExamController failedExamController,
            SubjectController subjectController)
        {
            InitializeComponent();
            _studentController = studentController ?? throw new ArgumentNullException(nameof(studentController));
            _addressController = addressController ?? throw new ArgumentNullException(nameof(addressController));
            _gradeController = gradeController ?? throw new ArgumentNullException(nameof(gradeController));
            _failedExamController = failedExamController ?? throw new ArgumentNullException(nameof(failedExamController));
            _subjectController = subjectController ?? throw new ArgumentNullException(nameof(subjectController));

            Student = new StudentDTO(model);
            Address = new AddressDTO(model.Address ?? new Address());
            GradesForStudent = new ObservableCollection<Grade>(_gradeController.ForStudent(Student.Id));
            FailedExams = new ObservableCollection<FailedExam>(_failedExamController.getFaieldExamsForStudent(Student.Id));
            UpdateAverageGradeAndEspb();

            GradesForStudent.CollectionChanged += (s, e) => UpdateAverageGradeAndEspb();
            DataContext = this;
        }

        // Passed Exams logic
        private void PonistiOcenu_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedGrade == null)
            {
                MessageBox.Show("Select a grade to remove.");
                return;
            }

            var studentId = Student.Id;
            var gradeId = SelectedGrade.Id;
            var subject = SelectedGrade.Subject;

            _gradeController.Remove(gradeId);
            var failed = _failedExamController.Add(_studentController.FindById(studentId), subject);
            FailedExams.Add(failed);
            GradesForStudent.Remove(SelectedGrade);

            var studentToUpdate = _studentController.FindById(studentId);
            if (studentToUpdate != null)
            {
                var gradeToRemove = studentToUpdate.PassedExams?.FirstOrDefault(g => g.Id == gradeId);
                if (gradeToRemove != null)
                    studentToUpdate.PassedExams.Remove(gradeToRemove);

                studentToUpdate.RecalculateAvgGrade();
                studentToUpdate.RecalculateTotalESPB();
            }

            SelectedGrade = null;
        }

        private void UpdateAverageGradeAndEspb()
        {
            if (GradesForStudent == null || GradesForStudent.Count == 0)
            {
                AverageGrade = 0;
                TotalEspb = 0;
                return;
            }
            AverageGrade = Math.Round(GradesForStudent.Average(g => g.ValueOfGrade), 2);
            TotalEspb = GradesForStudent.Sum(g => g.Subject.Espb);
        }

        // Failed Exams logic

        private void AddFailed_Click(object sender, RoutedEventArgs e)
        {
            var allSubjects = _subjectController.All();
            var passedSubjects = _gradeController.ForStudent(Student.Id);
            var failedSubjects = _failedExamController.getFaieldExamsForStudent(Student.Id);
            var filtered = allSubjects
                .Where(s => !passedSubjects.Any(p => p.Subject.Id == s.Id)
                        && !failedSubjects.Any(f => f.Subject.Id == s.Id)
                        && s.YearOfStudy <= Student.CurrentYearBinding)
                .ToList();

            var dialog = new AddFailedExamDialog(new ObservableCollection<Subject>(filtered));
            if (dialog.ShowDialog() == true)
            {
                Subject selectedSubject = dialog.GetSelectedSubject();
                FailedExam failedExam = _failedExamController.Add(_studentController.FindById(Student.Id), selectedSubject);
                FailedExams.Add(failedExam);
            }
        }

        private void DeleteFailed_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedFailedExam == null)
            {
                MessageBox.Show("Select a subject to remove.");
                return;
            }

            if (MessageBox.Show("Remove selected subject?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _failedExamController.Remove(SelectedFailedExam.Id);
                FailedExams.Remove(SelectedFailedExam);
                SelectedFailedExam = null;
            }
        }

        private void AddGrade_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedFailedExam == null)
            {
                MessageBox.Show("Select a failed exam to grade.");
                return;
            }

            var dialog = new AddGradeDialog(SelectedFailedExam.Subject);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true && dialog.Confirmed)
            {
                int gradeValue = dialog.GetGradeValue();
                DateOnly? examDate = dialog.GetExamDate();
                Grade newGrade = new Grade
                {
                    Student = _studentController.FindById(Student.Id),
                    Subject = SelectedFailedExam.Subject,
                    ValueOfGrade = gradeValue,
                    ExamDate = (DateOnly)examDate
                };
                _gradeController.Add(newGrade.Student, newGrade.Subject, gradeValue, (DateOnly)examDate);
                GradesForStudent.Add(newGrade);

                _failedExamController.Remove(SelectedFailedExam.Id);
                FailedExams.Remove(SelectedFailedExam);
                SelectedFailedExam = null;
            }
        }

        // Save/Close/Validation
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var errors = new List<string>();
            foreach (var prop in new[] { "Name", "Surname", "DateOfBirth", "Indeks", "Email" })
            {
                var error = Student[prop];
                if (!string.IsNullOrEmpty(error))
                    errors.Add(error);
            }

            if (!string.IsNullOrEmpty(Student.IsValid) || !string.IsNullOrEmpty(Address["AddressBinding"]))
            {
                MessageBox.Show(Student.IsValid + "\n" + Address["AddressBinding"], "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Validation Errors", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var updated = Student.ToStudent();
            var addr = Address.ToAddress();
            addr.Id = Address.Id;
            var savedAddr = _addressController.Update(addr) ?? addr;
            updated.Address = savedAddr;

            _studentController.Update(updated);
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void TabControl_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (e.Source is System.Windows.Controls.TabControl)
            {
                var tab = ((System.Windows.Controls.TabControl)sender).SelectedItem as System.Windows.Controls.TabItem;
                if (tab != null && (tab.Header.ToString() == "Failed Exams" || tab.Header.ToString().Contains("Failed")))
                {
                    RefreshFailedExamsFromFiles();
                }
            }
        }

        private void RefreshFailedExamsFromFiles()
        {
            // Get all failed exam records for this student from failedexams.txt
            var failedExams = new List<FailedExam>();
            var subjectDict = System.IO.File.ReadAllLines("Data/subjects.txt")
                .Select(line => line.Split('|'))
                .Where(parts => parts.Length >= 2)
                .ToDictionary(
                    parts => int.Parse(parts[0]), // int ID
                    parts => new Subject
                    {
                        Id = int.Parse(parts[0]),
                        id = parts[1],
                        Name = parts[2],
                        Semester = parts[3],
                        YearOfStudy = int.Parse(parts[4]),
                        // If you want ESPB and more, parse parts[6], etc.
                        Espb = parts.Length > 6 ? int.Parse(parts[6]) : 0,
                    });

            foreach (var line in System.IO.File.ReadAllLines("Data/failedexams.txt"))
            {
                var parts = line.Split('|');
                if (parts.Length < 3)
                    continue;

                int studentId = int.Parse(parts[1]);
                int subjectId = int.Parse(parts[2]);
                int failedExamId = int.Parse(parts[0]);
                if (studentId == Student.Id)
                {
                    if (subjectDict.TryGetValue(subjectId, out var subject))
                    {
                        failedExams.Add(new FailedExam
                        {
                            Id = failedExamId,
                            Student = _studentController.FindById(studentId),
                            Subject = subject
                        });
                    }
                }
            }
            FailedExams = new ObservableCollection<FailedExam>(failedExams);
            OnPropertyChanged(nameof(FailedExams));
        }

        private void ShowCurrentProfessors_Click(object sender, RoutedEventArgs e)
        {
            int studentId = Student.Id;

            // --- 1. Gather all failed exam subject IDs for this student ---
            var failedSubjectIds = new HashSet<int>();
            foreach (var line in System.IO.File.ReadAllLines("Data/failedexams.txt"))
            {
                var parts = line.Split('|');
                if (parts.Length < 3) continue;
                int failedStudentId = int.Parse(parts[1]);
                if (failedStudentId == studentId)
                {
                    int subjectId = int.Parse(parts[2]);
                    failedSubjectIds.Add(subjectId);
                }
            }
            if (failedSubjectIds.Count == 0)
            {
                MessageBox.Show("This student has no failed exams.", "Current Professors", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // --- 2. For these subject IDs, collect all professor IDs from subjects.txt ---
            var professorIds = new HashSet<int>();
            foreach (var line in System.IO.File.ReadAllLines("Data/subjects.txt"))
            {
                var parts = line.Split('|');
                if (parts.Length < 6) continue;
                int subjectId = int.Parse(parts[0]);
                if (failedSubjectIds.Contains(subjectId))
                {
                    int profId;
                    if (int.TryParse(parts[5], out profId))
                        professorIds.Add(profId);
                }
            }
            if (professorIds.Count == 0)
            {
                MessageBox.Show("This student has failed exams, but none have an assigned professor.", "Current Professors", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // --- 3. For these professor IDs, collect names and surnames from professors.txt ---
            var professorNames = new HashSet<string>();
            foreach (var line in System.IO.File.ReadAllLines("Data/professors.txt"))
            {
                var parts = line.Split('|');
                if (parts.Length < 3) continue;
                int profId = int.Parse(parts[0]);
                if (professorIds.Contains(profId))
                {
                    // Adjust indexes: assuming 1 = surname, 2 = name, swap if needed
                    string fullName = parts[2].Trim() + " " + parts[1].Trim();
                    professorNames.Add(fullName);
                }
            }
            if (professorNames.Count == 0)
            {
                MessageBox.Show("This student has failed exams, but professor info could not be found.", "Current Professors", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // --- 4. Show the pop-up ---
            string list = string.Join("\n", professorNames.OrderBy(x => x));
            MessageBox.Show($"Current professors:\n{list}", "Current Professors", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Data binding helpers
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}