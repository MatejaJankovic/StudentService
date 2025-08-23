using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using StudentService.Controllers;
using StudentService.Model;
using GUI.View.StudentView;
using GUI.View.ProfessorView;
using GUI.View.SubjectView;
using GUI.View.DepartmentView;

namespace GUI
{
    public partial class MainWindow : Window
    {
        // Controllers
        private readonly StudentController _studentController = new();
        private readonly ProfessorController _professorController = new();
        private readonly SubjectController _subjectController = new();
        private readonly GradeController _gradeController = new();
        private readonly DepartmentController _departmentController = new();
        private readonly AddressController _addressController = new();
        private readonly FailedExamController _failedExamController = new();

        // Data for tabs
        public ObservableCollection<Student> Students { get; } = new();
        public ObservableCollection<Professor> Professors { get; } = new();
        public ObservableCollection<Subject> Subjects { get; } = new();
        public ObservableCollection<Department> Departments { get; } = new();

        // Selected items
        public Student? SelectedStudent { get; set; }
        public Professor? SelectedProfessor { get; set; }
        public Subject? SelectedSubject { get; set; }
        public Department? SelectedDepartment { get; set; }

        // Clock
        private readonly DispatcherTimer _clock = new();

        public MainWindow()
        {
            InitializeComponent();

            // Window sizing (¾ of screen) and center
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;

            DataContext = this;

            // Load data
            LoadAll();

            // Status + clock
            MainTabs.SelectionChanged += OnTabChanged;
            UpdateStatusAppAndTab();
            _clock.Interval = TimeSpan.FromSeconds(1);
            _clock.Tick += (_, __) => UpdateClock();
            _clock.Start();
            UpdateClock();
        }

        private void LoadAll()
        {
            // Base lists
            RefreshCollection(Students, _studentController.All());
            RefreshCollection(Professors, _professorController.All());
            RefreshCollection(Subjects, _subjectController.All());
            RefreshCollection(Departments, _departmentController.All());

            // Optional: resolve relationships (professor on subject, department boss, etc.)
            // If DepartmentDAO stores only boss Ids, resolve via controller call:
            _departmentController.ResolveDepartmentBosses(Professors.ToList());

            // If subjects keep only professor Id, rebind to live instances:
            foreach (var s in Subjects)
            {
                if (s.Professor != null)
                {
                    var p = Professors.FirstOrDefault(pp => pp.Id == s.Professor.Id);
                    if (p != null) s.Professor = p;
                }
            }
        }

        private static void RefreshCollection<T>(ObservableCollection<T> target, System.Collections.Generic.List<T> source)
        {
            target.Clear();
            foreach (var item in source) target.Add(item);
        }

        // Status bar
        private void UpdateClock()
        {
            var now = DateTime.Now;
            StatusDate.Text = now.ToString("yyyy-MM-dd");
            StatusTime.Text = now.ToString("HH:mm:ss");
        }

        private void UpdateStatusAppAndTab()
        {
            if (MainTabs.SelectedItem is TabItem tab)
                StatusAppAndTab.Text = $"Studentska služba - {tab.Header}";
        }

        private void OnTabChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
                UpdateStatusAppAndTab();
        }

        // File -> Open -> Switch tabs or open management windows
        private void OnOpenStudents(object sender, RoutedEventArgs e) => MainTabs.SelectedItem = TabStudents;
        private void OnOpenSubjects(object sender, RoutedEventArgs e) => MainTabs.SelectedItem = TabSubjects;

        // These open full-featured management windows (optional).
        // If you prefer to stay within tabs only, comment these and just switch to tabs.
        private void OnOpenProfessors(object sender, RoutedEventArgs e)
        {
            // Either: switch to tab
            MainTabs.SelectedItem = TabProfessors;
            // Or open separate window:
            // var win = new ProfessorListView(_professorController, _addressController, _departmentController);
            // win.Owner = this;
            // win.Show();
        }

        private void OnOpenDepartments(object sender, RoutedEventArgs e)
        {
            MainTabs.SelectedItem = TabDepartments;
            // Or open separate window:
            // var win = new DepartmentView(_departmentController, _professorController);
            // win.Owner = this;
            // win.Show();
        }

        // File -> Save (DAOs already persist on mutation; keep for UX)
        private void OnSaveClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Stanje je sačuvano (persistira se pri svakoj izmeni).", "Save",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OnCloseClick(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

        // New/Edit/Delete — routed by active tab
        private void OnNewClick(object sender, RoutedEventArgs e)
        {
            var tab = (MainTabs.SelectedItem as TabItem)?.Name;
            if (tab == nameof(TabStudents))
            {
                var win = new AddStudent(_studentController, _addressController);
                if (win.ShowDialog() == true) LoadAll();
            }
            else if (tab == nameof(TabProfessors))
            {
                // If your AddProfessor has (ProfessorController, AddressController, DepartmentController), pass all three.
                var win = new AddProfessor(_professorController, _addressController, _departmentController);
                if (win.ShowDialog() == true) LoadAll();
            }
            else if (tab == nameof(TabSubjects))
            {
                var win = new AddSubject(_subjectController);
                if (win.ShowDialog() == true) LoadAll();
            }
            else if (tab == nameof(TabDepartments))
            {
                var win = new AddDepartment(_departmentController);
                if (win.ShowDialog() == true) LoadAll();
            }
        }

        private void OnEditClick(object sender, RoutedEventArgs e)
        {
            var tab = (MainTabs.SelectedItem as TabItem)?.Name;
            if (tab == nameof(TabStudents))
            {
                if (SelectedStudent == null) { MessageBox.Show("Izaberite studenta."); return; }
                var win = new UpdateStudent(
                    _studentController,
                    _addressController,
                    SelectedStudent,
                    _gradeController,
                    _failedExamController,
                    _subjectController);
                if (win.ShowDialog() == true) LoadAll();
            }
            else if (tab == nameof(TabProfessors))
            {
                if (SelectedProfessor == null) { MessageBox.Show("Izaberite profesora."); return; }
                var win = new UpgradeProfessor(_professorController, _addressController, _departmentController, SelectedProfessor);
                win.ShowDialog();
                LoadAll();
            }
            /*
            else if (tab == nameof(TabSubjects))
            {
                if (SelectedSubject == null) { MessageBox.Show("Izaberite predmet."); return; }
                var win = new UpdateSubject(_subjectController, SelectedSubject);
                win.ShowDialog();
                LoadAll();
            }*/
            else if (tab == nameof(TabDepartments))
            {
                if (SelectedDepartment == null) { MessageBox.Show("Izaberite katedru."); return; }
                var win = new UpgradeDepartment(_departmentController, SelectedDepartment);
                win.ShowDialog();
                LoadAll();
            }
        }

        private void OnDeleteClick(object sender, RoutedEventArgs e)
        {
            var tab = (MainTabs.SelectedItem as TabItem)?.Name;
            if (tab == nameof(TabStudents))
            {
                if (SelectedStudent == null) { MessageBox.Show("Izaberite studenta za brisanje."); return; }
                if (MessageBox.Show("Obrisati izabranog studenta?", "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    var addrId = SelectedStudent.Address?.Id;
                    _studentController.Remove(SelectedStudent.Id);
                    if (addrId.HasValue) _addressController.Remove(addrId.Value);
                    LoadAll();
                }
            }
            else if (tab == nameof(TabProfessors))
            {
                if (SelectedProfessor == null) { MessageBox.Show("Izaberite profesora za brisanje."); return; }
                if (MessageBox.Show("Obrisati izabranog profesora?", "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    var addrId = SelectedProfessor.Address?.Id;
                    _professorController.Remove(SelectedProfessor.Id);
                    if (addrId.HasValue) _addressController.Remove(addrId.Value);
                    LoadAll();
                }
            }
            else if (tab == nameof(TabSubjects))
            {
                if (SelectedSubject == null) { MessageBox.Show("Izaberite predmet za brisanje."); return; }
                if (MessageBox.Show("Obrisati izabrani predmet?", "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _subjectController.Remove(SelectedSubject.Id);
                    LoadAll();
                }
            }
            else if (tab == nameof(TabDepartments))
            {
                if (SelectedDepartment == null) { MessageBox.Show("Izaberite katedru za brisanje."); return; }
                if (MessageBox.Show("Obrisati izabranu katedru?", "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _departmentController.Remove(SelectedDepartment.Id);
                    LoadAll();
                }
            }
        }

        // Search across active tab (simple contains)
        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            var q = (SearchBox.Text ?? string.Empty).Trim().ToLowerInvariant();
            var tab = (MainTabs.SelectedItem as TabItem)?.Name;
            if (string.IsNullOrWhiteSpace(q))
            {
                LoadAll();
                return;
            }

            if (tab == nameof(TabStudents))
            {
                var all = _studentController.All();
                var filtered = all.Where(s =>
                    (s.Surname ?? "").ToLower().Contains(q) ||
                    (s.Name ?? "").ToLower().Contains(q) ||
                    (s.Index?.ToString() ?? "").ToLower().Contains(q)).ToList();
                RefreshCollection(Students, filtered);
            }
            else if (tab == nameof(TabProfessors))
            {
                var all = _professorController.All();
                var filtered = all.Where(p =>
                    (p.Surname ?? "").ToLower().Contains(q) ||
                    (p.Name ?? "").ToLower().Contains(q) ||
                    (p.Email ?? "").ToLower().Contains(q)).ToList();
                RefreshCollection(Professors, filtered);
            }
            else if (tab == nameof(TabSubjects))
            {
                var all = _subjectController.All();
                var filtered = all.Where(s =>
                    (s.Name ?? "").ToLower().Contains(q) ||
                    (s.id ?? "").ToLower().Contains(q)).ToList();
                RefreshCollection(Subjects, filtered);
            }
            else if (tab == nameof(TabDepartments))
            {
                var all = _departmentController.All();
                var filtered = all.Where(d =>
                    (d.DepartmentID ?? "").ToLower().Contains(q) ||
                    (d.DepartmentName ?? "").ToLower().Contains(q) ||
                    (((d.DepartmentBoss?.Name ?? "") + " " + (d.DepartmentBoss?.Surname ?? "")).ToLower().Contains(q))
                ).ToList();
                RefreshCollection(Departments, filtered);
            }
        }

        // Sorting handler for all grids
        private void OnGridSorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;
            var descending = e.Column.SortDirection == ListSortDirection.Ascending;
            e.Column.SortDirection = descending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            var sortMember = e.Column.SortMemberPath ?? e.Column.Header?.ToString() ?? "";

            if (sender == GridStudents)
            {
                var sorted = descending
                    ? Students.OrderByDescending(s => GetComparable(s, sortMember)).ToList()
                    : Students.OrderBy(s => GetComparable(s, sortMember)).ToList();
                RefreshCollection(Students, sorted);
            }
            else if (sender == GridProfessors)
            {
                var sorted = descending
                    ? Professors.OrderByDescending(p => GetComparable(p, sortMember)).ToList()
                    : Professors.OrderBy(p => GetComparable(p, sortMember)).ToList();
                RefreshCollection(Professors, sorted);
            }
            else if (sender == GridSubjects)
            {
                var sorted = descending
                    ? Subjects.OrderByDescending(s => GetComparable(s, sortMember)).ToList()
                    : Subjects.OrderBy(s => GetComparable(s, sortMember)).ToList();
                RefreshCollection(Subjects, sorted);
            }
            else if (sender == GridDepartments)
            {
                var sorted = descending
                    ? Departments.OrderByDescending(d => GetComparable(d, sortMember)).ToList()
                    : Departments.OrderBy(d => GetComparable(d, sortMember)).ToList();
                RefreshCollection(Departments, sorted);
            }
        }

        private IComparable? GetComparable(object obj, string property)
        {
            // Special case: Student.Index is complex; sort by tuple (prefix, number, year)
            if (obj is Student s && (property == "Index" || property == "index"))
            {
                var tuple = ParseIndexTuple(s);
                return tuple; // Tuple implements IComparable
            }

            var prop = obj.GetType().GetProperty(property);
            var val = prop?.GetValue(obj);
            if (val is null) return string.Empty;
            if (val is IComparable cmp) return cmp;

            // Fallback: string representation
            return val.ToString();
        }

        private Tuple<string, int, int> ParseIndexTuple(Student s)
        {
            var text = s.Index?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(text)) return Tuple.Create("", 0, 0);
            var parts = text.Split('/');
            if (parts.Length != 3) return Tuple.Create(text.ToLowerInvariant(), 0, 0);

            var prefix = parts[0].ToLowerInvariant();
            _ = int.TryParse(parts[1], out var num);
            _ = int.TryParse(parts[2], out var year);
            return Tuple.Create(prefix, num, year);
        }

        // Help
        private void OnAboutClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Studentska služba — WPF\nVerzija: 1.0\n\nAutori:\n- (unesite kratke bio podatke)",
                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
    }
}
