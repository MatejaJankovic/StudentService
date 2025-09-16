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
        // --- Controllers ---
        private readonly StudentController _studentController = new();
        private readonly ProfessorController _professorController = new();
        private readonly SubjectController _subjectController = new();
        private readonly GradeController _gradeController = new();
        private readonly DepartmentController _departmentController = new();
        private readonly AddressController _addressController = new();
        private readonly FailedExamController _failedExamController = new();

        // --- Observable Data (for grids) ---
        public ObservableCollection<Student> Students { get; } = new();
        public ObservableCollection<Professor> Professors { get; } = new();
        public ObservableCollection<Subject> Subjects { get; } = new();
        public ObservableCollection<Department> Departments { get; } = new();

        // --- Selection ---
        public Student? SelectedStudent { get; set; }
        public Professor? SelectedProfessor { get; set; }
        public Subject? SelectedSubject { get; set; }
        public Department? SelectedDepartment { get; set; }

        // --- Status bar clock (minute refresh) ---
        private readonly DispatcherTimer _clock = new();
        private const string AppName = "StudentskaSluzba";

        // --- Pagination State and Cache ---
        private const int PageSize = 16;
        private int StudentsPage = 1, ProfessorsPage = 1, SubjectsPage = 1, DepartmentsPage = 1;
        private int StudentsTotalPages = 1, ProfessorsTotalPages = 1, SubjectsTotalPages = 1, DepartmentsTotalPages = 1;

        private System.Collections.Generic.List<Student> _studentsBacking = new();
        private System.Collections.Generic.List<Professor> _professorsBacking = new();
        private System.Collections.Generic.List<Subject> _subjectsBacking = new();
        private System.Collections.Generic.List<Department> _departmentsBacking = new();

        private string _studentsSearch = "", _professorsSearch = "", _subjectsSearch = "", _departmentsSearch = "";
        private string _studentsSort = "Index", _professorsSort = "Name", _subjectsSort = "id", _departmentsSort = "DepartmentID";
        private bool _studentsDesc = false, _professorsDesc = false, _subjectsDesc = false, _departmentsDesc = false;

        public MainWindow()
        {
            InitializeComponent();
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            DataContext = this;

            // Status bar: inicijalno popuni + osvežavaj svake minute
            UpdateClock();
            _clock.Interval = TimeSpan.FromMinutes(1);
            _clock.Tick += (_, __) => UpdateClock();
            _clock.Start();

            // Tekst levo: naziv aplikacije + aktivna kartica
            MainTabs.SelectionChanged += OnTabChanged;
            UpdateStatusAppAndTab();

            LoadAll();
        }

        protected override void OnClosed(EventArgs e)
        {
            _clock.Stop();
            base.OnClosed(e);
        }

        // --------------- LOAD and REFRESH---------------
        private void LoadAll()
        {
            _studentsBacking = _studentController.All();
            _professorsBacking = _professorController.All();
            _subjectsBacking = _subjectController.All();
            _departmentsBacking = _departmentController.All();

            _departmentController.ResolveDepartmentBosses(_professorsBacking);

            _studentsSearch = _professorsSearch = _subjectsSearch = _departmentsSearch = "";
            _studentsSort = "Index"; _studentsDesc = false; StudentsPage = 1;
            _professorsSort = "Name"; _professorsDesc = false; ProfessorsPage = 1;
            _subjectsSort = "id"; _subjectsDesc = false; SubjectsPage = 1;
            _departmentsSort = "DepartmentID"; _departmentsDesc = false; DepartmentsPage = 1;

            UpdateStudentsPage();
            UpdateProfessorsPage();
            UpdateSubjectsPage();
            UpdateDepartmentsPage();
        }

        // --- Paging methods for each tab ---
        private void UpdateStudentsPage()
        {
            var filtered = _studentsBacking.Where(s =>
                _studentsSearch == "" ||
                (s.Surname ?? "").ToLower().Contains(_studentsSearch) ||
                (s.Name ?? "").ToLower().Contains(_studentsSearch) ||
                (s.Index?.ToString() ?? "").ToLower().Contains(_studentsSearch));
            var sorted = _studentsDesc
                ? filtered.OrderByDescending(s => GetComparable(s, _studentsSort))
                : filtered.OrderBy(s => GetComparable(s, _studentsSort));
            var total = sorted.Count();
            StudentsTotalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
            StudentsPage = Math.Min(StudentsPage, StudentsTotalPages);
            var pageItems = sorted.Skip((StudentsPage - 1) * PageSize).Take(PageSize).ToList();
            Students.Clear();
            foreach (var s in pageItems) Students.Add(s);

            if (StudentsPageInfo != null)
                StudentsPageInfo.Text = $"{StudentsPage} / {StudentsTotalPages}";
        }

        private void UpdateProfessorsPage()
        {
            var filtered = _professorsBacking.Where(p =>
                _professorsSearch == "" ||
                (p.Surname ?? "").ToLower().Contains(_professorsSearch) ||
                (p.Name ?? "").ToLower().Contains(_professorsSearch) ||
                (p.Email ?? "").ToLower().Contains(_professorsSearch));
            var sorted = _professorsDesc
                ? filtered.OrderByDescending(p => GetComparable(p, _professorsSort))
                : filtered.OrderBy(p => GetComparable(p, _professorsSort));
            var total = sorted.Count();
            ProfessorsTotalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
            ProfessorsPage = Math.Min(ProfessorsPage, ProfessorsTotalPages);
            var pageItems = sorted.Skip((ProfessorsPage - 1) * PageSize).Take(PageSize).ToList();
            Professors.Clear();
            foreach (var p in pageItems) Professors.Add(p);

            if (ProfessorsPageInfo != null)
                ProfessorsPageInfo.Text = $"{ProfessorsPage} / {ProfessorsTotalPages}";
        }

        private void UpdateSubjectsPage()
        {
            var filtered = _subjectsBacking.Where(s =>
                _subjectsSearch == "" ||
                (s.Name ?? "").ToLower().Contains(_subjectsSearch) ||
                (s.id ?? "").ToLower().Contains(_subjectsSearch));
            var sorted = _subjectsDesc
                ? filtered.OrderByDescending(s => GetComparable(s, _subjectsSort))
                : filtered.OrderBy(s => GetComparable(s, _subjectsSort));
            var total = sorted.Count();
            SubjectsTotalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
            SubjectsPage = Math.Min(SubjectsPage, SubjectsTotalPages);
            var pageItems = sorted.Skip((SubjectsPage - 1) * PageSize).Take(PageSize).ToList();
            Subjects.Clear();
            foreach (var s in pageItems) Subjects.Add(s);

            if (SubjectsPageInfo != null)
                SubjectsPageInfo.Text = $"{SubjectsPage} / {SubjectsTotalPages}";
        }

        private void UpdateDepartmentsPage()
        {
            var filtered = _departmentsBacking.Where(d =>
                _departmentsSearch == "" ||
                (d.DepartmentID ?? "").ToLower().Contains(_departmentsSearch) ||
                (d.DepartmentName ?? "").ToLower().Contains(_departmentsSearch) ||
                (((d.DepartmentBoss?.Name ?? "") + " " + (d.DepartmentBoss?.Surname ?? "")).ToLower().Contains(_departmentsSearch)));
            var sorted = _departmentsDesc
                ? filtered.OrderByDescending(d => GetComparable(d, _departmentsSort))
                : filtered.OrderBy(d => GetComparable(d, _departmentsSort));
            var total = sorted.Count();
            DepartmentsTotalPages = Math.Max(1, (total + PageSize - 1) / PageSize);
            DepartmentsPage = Math.Min(DepartmentsPage, DepartmentsTotalPages);
            var pageItems = sorted.Skip((DepartmentsPage - 1) * PageSize).Take(PageSize).ToList();
            Departments.Clear();
            foreach (var d in pageItems) Departments.Add(d);

            if (DepartmentsPageInfo != null)
                DepartmentsPageInfo.Text = $"{DepartmentsPage} / {DepartmentsTotalPages}";
        }

        // --- Paging controls handlers ---
        private void OnNextPageClick(object sender, RoutedEventArgs e)
        {
            var tab = (MainTabs.SelectedItem as TabItem)?.Name;
            switch (tab)
            {
                case "TabStudents":
                    if (StudentsPage < StudentsTotalPages) { StudentsPage++; UpdateStudentsPage(); }
                    break;
                case "TabProfessors":
                    if (ProfessorsPage < ProfessorsTotalPages) { ProfessorsPage++; UpdateProfessorsPage(); }
                    break;
                case "TabSubjects":
                    if (SubjectsPage < SubjectsTotalPages) { SubjectsPage++; UpdateSubjectsPage(); }
                    break;
                case "TabDepartments":
                    if (DepartmentsPage < DepartmentsTotalPages) { DepartmentsPage++; UpdateDepartmentsPage(); }
                    break;
            }
        }
        private void OnPrevPageClick(object sender, RoutedEventArgs e)
        {
            var tab = (MainTabs.SelectedItem as TabItem)?.Name;
            switch (tab)
            {
                case "TabStudents":
                    if (StudentsPage > 1) { StudentsPage--; UpdateStudentsPage(); }
                    break;
                case "TabProfessors":
                    if (ProfessorsPage > 1) { ProfessorsPage--; UpdateProfessorsPage(); }
                    break;
                case "TabSubjects":
                    if (SubjectsPage > 1) { SubjectsPage--; UpdateSubjectsPage(); }
                    break;
                case "TabDepartments":
                    if (DepartmentsPage > 1) { DepartmentsPage--; UpdateDepartmentsPage(); }
                    break;
            }
        }

        // ------------ Search handler ----------
        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            var q = (SearchBox.Text ?? string.Empty).Trim().ToLowerInvariant();
            var tab = (MainTabs.SelectedItem as TabItem)?.Name;
            if (string.IsNullOrWhiteSpace(q)) q = "";

            switch (tab)
            {
                case "TabStudents":
                    _studentsSearch = q; StudentsPage = 1; UpdateStudentsPage(); break;
                case "TabProfessors":
                    _professorsSearch = q; ProfessorsPage = 1; UpdateProfessorsPage(); break;
                case "TabSubjects":
                    _subjectsSearch = q; SubjectsPage = 1; UpdateSubjectsPage(); break;
                case "TabDepartments":
                    _departmentsSearch = q; DepartmentsPage = 1; UpdateDepartmentsPage(); break;
            }
        }

        // ---------------- Sorting handler -------------
        private void OnGridSorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;
            var sortMember = e.Column.SortMemberPath ?? e.Column.Header?.ToString() ?? "";
            var descending = e.Column.SortDirection == ListSortDirection.Ascending;
            e.Column.SortDirection = descending ? ListSortDirection.Descending : ListSortDirection.Ascending;

            if (sender == GridStudents)
            {
                _studentsSort = sortMember; _studentsDesc = descending; StudentsPage = 1; UpdateStudentsPage();
            }
            else if (sender == GridProfessors)
            {
                _professorsSort = sortMember; _professorsDesc = descending; ProfessorsPage = 1; UpdateProfessorsPage();
            }
            else if (sender == GridSubjects)
            {
                _subjectsSort = sortMember; _subjectsDesc = descending; SubjectsPage = 1; UpdateSubjectsPage();
            }
            else if (sender == GridDepartments)
            {
                _departmentsSort = sortMember; _departmentsDesc = descending; DepartmentsPage = 1; UpdateDepartmentsPage();
            }
        }

        // ----------- Tab change -> status ----------
        private void OnTabChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl) UpdateStatusAppAndTab();
        }

        private void UpdateStatusAppAndTab()
        {
            if (MainTabs.SelectedItem is TabItem tab)
                StatusAppAndTab.Text = $"{AppName} - {tab.Header}";
        }

        private void UpdateClock()
        {
            var now = DateTime.Now;
            Date.Content = now.ToString("dd.MM.yyyy");
            Time.Content = now.ToString("HH:mm");
        }

        // ------------- OPEN/SAVE/NEW/EDIT/DELETE -------------
        private void OnOpenStudents(object sender, RoutedEventArgs e) => MainTabs.SelectedItem = TabStudents;
        private void OnOpenProfessors(object sender, RoutedEventArgs e) => MainTabs.SelectedItem = TabProfessors;
        private void OnOpenSubjects(object sender, RoutedEventArgs e) => MainTabs.SelectedItem = TabSubjects;
        private void OnOpenDepartments(object sender, RoutedEventArgs e) => MainTabs.SelectedItem = TabDepartments;

        private void OnSaveClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Stanje je sačuvano (persistira se pri svakoj izmeni).", "Sačuvano",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OnCloseClick(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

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
                var win = new UpgradeProfessor(_professorController, SelectedProfessor, _subjectController, _studentController, _addressController);
                win.ShowDialog();
                LoadAll();
            }
            else if (tab == nameof(TabSubjects))
            {
                // >>> DODATO: otvaranje UpdateSubject za karticu Predmeti
                if (SelectedSubject == null) { MessageBox.Show("Izaberite predmet."); return; }
                var win = new UpdateSubject(SelectedSubject, _subjectController, _professorController) { Owner = this };
                if (win.ShowDialog() == true) LoadAll();
            }
            else if (tab == nameof(TabDepartments))
            {
                if (SelectedDepartment == null) { MessageBox.Show("Izaberite katedru."); return; }

                var win = new EditDepartment(
                    SelectedDepartment,
                    _departmentController,
                    _professorController)
                {
                    Owner = this
                };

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
                if (SelectedDepartment == null) { MessageBox.Show("Izaberite katedru."); return; }
                _departmentController.Remove(SelectedDepartment.Id);
                LoadAll();
            }
        }

        private IComparable? GetComparable(object obj, string property)
        {
            if (obj is Student s && (property == "Index" || property == "index"))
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
            var prop = obj.GetType().GetProperty(property);
            var val = prop?.GetValue(obj);
            if (val is null) return string.Empty;
            if (val is IComparable cmp) return cmp;
            return val.ToString();
        }

        private void OnAboutClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Studentska služba — WPF\nVerzija: 1.0\n\nAutori:\n- Mateja Janković | Godište: 2003. | Bačka Palanka\n- Dejan Mihajlović | Godište: 2003. | Doboj",
                "O aplikaciji",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        // (opciono) menjanje jezika ostaje, bez izmene status bara
        private void SetLanguage_En(object sender, RoutedEventArgs e) => SetLanguage("en");
        private void SetLanguage_Sr(object sender, RoutedEventArgs e) => SetLanguage("sr");

        public void SetLanguage(string cultureCode)
        {
            var culture = new System.Globalization.CultureInfo(cultureCode);
            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            Properties.Resources.Culture = culture;
            new MainWindow().Show();
            Close();
        }
    }
}
