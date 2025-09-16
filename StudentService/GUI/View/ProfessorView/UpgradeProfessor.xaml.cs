using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using GUI.DTO;
using GUI.View.SubjectView;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.ProfessorView
{
    public partial class UpgradeProfessor : Window, INotifyPropertyChanged
    {
        public ProfessorDTO Professor { get; set; }
        public AddressDTO Address { get; set; }
        public ObservableCollection<Subject> SubjectsTaught { get; set; }
        public ObservableCollection<Student> StudentsListening { get; set; }
        public ObservableCollection<Student> FilteredStudents { get; set; }
        public Subject SelectedSubject { get; set; }
        public ObservableCollection<string> AvailableTitles { get; set; }
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); FilterStudents(); }
        }
        private string _searchText = "";

        private readonly ProfessorController _professorController;
        private readonly AddressController _addressController;
        private readonly SubjectController _subjectController;
        private readonly StudentController _studentController;
        private Professor _original;

        public UpgradeProfessor(ProfessorController professorController, Professor original, SubjectController subjectController, StudentController studentController, AddressController addressController)
        {
            InitializeComponent();
            AvailableTitles = new ObservableCollection<string> {
            "Redovni profesor",
            "Vanredni profesor",
            "Docent"
            };
            DataContext = this;
            _professorController = professorController;
            _subjectController = subjectController;
            _studentController = studentController;
            _addressController = addressController;
            _original = original;

            Professor = new ProfessorDTO(original);
            Address = new AddressDTO(original.Address);
            SubjectsTaught = new ObservableCollection<Subject>(original.Subjects ?? new List<Subject>());
            SelectedSubject = null;
            SearchText = "";
            //LoadStudentsForProfessor();
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            // Validate and update logic
            // ... [same pattern as your finished project] ...
            Professor updatedProf = Professor.ToProfessor();
            Address addr = Address.ToAddress();
            addr.Id = Address.Id;
            if (addr.Id == 0) addr = _addressController.Add(addr); else _addressController.Update(addr);

            updatedProf.Address = addr;
            updatedProf.Subjects = SubjectsTaught.ToList();
            updatedProf.Id = _original.Id;
            updatedProf.Department = _original.Department; // If department change needed, add ComboBox binding

            _professorController.Update(updatedProf);
            DialogResult = true;
            Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void AddSubject_Click(object sender, RoutedEventArgs e)
        {
            // Show dialog to select subject from those not yet taught
            var allSubjects = new ObservableCollection<Subject>(_subjectController.All());
            var availableSubjects = new ObservableCollection<Subject>(allSubjects.Where(s => !SubjectsTaught.Any(t => t.Id == s.Id)));
            if (availableSubjects.Count == 0) { MessageBox.Show("Nema dostupnih predmeta."); return; }

            // Implement or reuse a subject selector window
            var selector = new SubjectSelectorWindow(availableSubjects, _original);
            if (selector.ShowDialog() == true)
            {
                var selected = selector.SelectedSubject;
                if (selected == null) { MessageBox.Show("Izaberite predmet."); return; }
                _professorController.AddSubject(_original.Id, selected);
                _subjectController.Update(selected);
                var refreshed = _professorController.FindById(_original.Id);
                SubjectsTaught.Clear();
                foreach (var s in refreshed.Subjects) SubjectsTaught.Add(s);
                //LoadStudentsForProfessor();
            }
        }

        private void RemoveSubject_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedSubject == null) { MessageBox.Show("Izaberite predmet za uklanjanje."); return; }
            var result = MessageBox.Show($"Sigurno ukloniti predmet \"{SelectedSubject.Name}\" od profesora?",
                "Potvrda uklanjanja", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _professorController.RemoveSubject(_original.Id, SelectedSubject.Id);
                _subjectController.RemoveProfessor(SelectedSubject.Id);
                var refreshed = _professorController.FindById(_original.Id);
                SubjectsTaught.Clear();
                foreach (var s in refreshed.Subjects) SubjectsTaught.Add(s);
                SelectedSubject = null;
                //LoadStudentsForProfessor();
            }
        }

        private void LoadStudentsForProfessor()
        {
            var subjectIds = SubjectsTaught.Select(s => s.Id).ToHashSet();
            var allStudents = _studentController.All();
            var relevant = new ObservableCollection<Student>();

            foreach (var student in allStudents)
            {
                // Does the student have a failed exam for any subject taught by this professor?
                bool failedOne = student.FailedExams != null &&
                                 student.FailedExams.Any(fail => fail.Subject != null && subjectIds.Contains(fail.Subject.Id));
                if (failedOne && !relevant.Any(s => s.Id == student.Id))
                {
                    relevant.Add(student);
                }
            }

            StudentsListening = relevant;
            FilterStudents();
        }

        private void FilterStudents()
        {
            if (StudentsListening == null) { FilteredStudents = new ObservableCollection<Student>(); return; }
            if (string.IsNullOrWhiteSpace(SearchText))
                FilteredStudents = new ObservableCollection<Student>(StudentsListening);
            else
            {
                string lower = SearchText.ToLowerInvariant();
                FilteredStudents = new ObservableCollection<Student>(StudentsListening.Where(
                    s => (s.Name ?? "").ToLower().Contains(lower)
                      || (s.Surname ?? "").ToLower().Contains(lower)));
            }
            OnPropertyChanged(nameof(FilteredStudents));
        }

        private void LoadStudentsForProfessorBruteForce()
        {
            int thisProfessorId = _original.Id;

            // --- Step 1: Find all subject IDs for this professor ---
            var professorSubjectIds = new HashSet<int>();
            foreach (var line in System.IO.File.ReadAllLines("Data/subjects.txt"))
            {
                var parts = line.Split('|'); // Adjust delimiter if necessary
                if (parts.Length < 6) continue;
                int subjectId = int.Parse(parts[0]);
                int professorIdInFile = string.IsNullOrWhiteSpace(parts[5]) ? -1 : int.Parse(parts[5]);
                if (professorIdInFile == thisProfessorId)
                    professorSubjectIds.Add(subjectId);
            }

            // --- Step 2: Find all student IDs who have failed those subjects ---
            var relevantStudentIds = new HashSet<int>();
            foreach (var line in System.IO.File.ReadAllLines("Data/failedexams.txt"))
            {
                var parts = line.Split('|');
                if (parts.Length < 3) continue;
                // Indexes: 0 = FailedExam.Id, 1 = StudentId, 2 = SubjectId
                int studentId = int.Parse(parts[1]);
                int subjectId = int.Parse(parts[2]);
                if (professorSubjectIds.Contains(subjectId))
                    relevantStudentIds.Add(studentId);
            }

            // --- Step 3: Load/display student info for these students ---
            var allStudents = System.IO.File.ReadAllLines("Data/students.txt")
                .Select(line => line.Split('|'))
                .Where(parts => parts.Length >= 4 && relevantStudentIds.Contains(int.Parse(parts[0])))
                .Select(parts => new Student
                {
                    Id = int.Parse(parts[0]),
                    Surname = parts[1],
                    Name = parts[2],
                    CurrentYear = int.Parse(parts[8]),
                    Index = StudentService.Model.Index.Parse(parts[7])
                    // Add more fields if needed
                })
                .ToList();

            StudentsListening = new ObservableCollection<Student>(allStudents);
            FilterStudents();
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
            {
                var tab = ((TabControl)sender).SelectedItem as TabItem;
                if (tab != null && (tab.Header.ToString() == "Studenti" || tab.Header.ToString().Contains("Student")))
                {
                    LoadStudentsForProfessorBruteForce();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}