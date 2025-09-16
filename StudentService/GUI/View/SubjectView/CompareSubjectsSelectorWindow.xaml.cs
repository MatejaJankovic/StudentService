using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using StudentService.Model; // Adjust namespace

namespace GUI.View.SubjectView
{
    public partial class CompareSubjectsSelectorWindow : Window
    {
        public Subject SelectedSubject => SubjectsListBox.SelectedItem as Subject;
        private int CurrentSubjectId;
        private List<Subject> Subjects;

        public CompareSubjectsSelectorWindow(int currentSubjectId)
        {
            InitializeComponent();
            CurrentSubjectId = currentSubjectId;
            // Load all subjects except the one being edited
            Subjects = File.ReadAllLines("Data/subjects.txt")
                .Select(line => line.Split('|'))
                .Where(parts => parts.Length >= 2 && int.TryParse(parts[0], out int id) && id != currentSubjectId)
                .Select(parts => new Subject
                {
                    Id = int.Parse(parts[0]),
                    Name = parts[2] // adjust index if Name is at another position
                })
                .ToList();

            SubjectsListBox.ItemsSource = Subjects;
        }

        private void Compare_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsListBox.SelectedItem == null)
            {
                MessageBox.Show("Select a subject to compare.");
                return;
            }
            int subjectA = CurrentSubjectId;
            int subjectB = SelectedSubject.Id;

            // --- 1. Students who failed or are attending both subjects ---
            var failedA = new HashSet<int>();
            var failedB = new HashSet<int>();
            foreach (var line in File.ReadAllLines("Data/failedexams.txt"))
            {
                var parts = line.Split('|');
                if (parts.Length < 3) continue;
                int studentId = int.Parse(parts[1]);
                int subjectId = int.Parse(parts[2]);
                if (subjectId == subjectA) failedA.Add(studentId);
                if (subjectId == subjectB) failedB.Add(studentId);
            }
            var attendingBoth = failedA.Intersect(failedB).ToList();

            // --- 2. Students who passed A, but failed B ---
            var passedA = new HashSet<int>();
            foreach (var line in File.ReadAllLines("Data/grades.txt"))
            {
                var parts = line.Split('|');
                if (parts.Length < 3) continue;
                int studentId = int.Parse(parts[1]);
                int subjectId = int.Parse(parts[2]);
                if (subjectId == subjectA)
                    passedA.Add(studentId);
            }
            // Already loaded failedB
            var passedA_failedB = passedA.Intersect(failedB).ToList();

            // --- 3. Load student names ---
            var studentsDict = File.ReadAllLines("Data/students.txt")
                .Select(line => line.Split('|'))
                .Where(parts => parts.Length >= 3)
                .ToDictionary(
                    parts => int.Parse(parts[0]),
                    parts => $"{parts[2]} {parts[1]}"
                );

            string attendingStr = attendingBoth.Count == 0
                ? "None"
                : string.Join(", ", attendingBoth.Where(studentsDict.ContainsKey).Select(id => studentsDict[id]));
            string passedFailedStr = passedA_failedB.Count == 0
                ? "None"
                : string.Join(", ", passedA_failedB.Where(studentsDict.ContainsKey).Select(id => studentsDict[id]));

            string msg =
                "Students that attend both subjects:\n" + attendingStr +
                "\n\nStudents that passed this subject but failed the selected subject:\n" + passedFailedStr;

            MessageBox.Show(msg, "Subject Comparison");
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}