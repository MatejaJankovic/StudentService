using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using GUI.DTO;
using GUI.View.SubjectView;
using StudentService.Controllers;
using StudentService.Model;

namespace GUI.View.SubjectView
{
    public partial class UpdateSubject : Window, INotifyPropertyChanged
    {
        private readonly SubjectController _subjectController;
        private readonly ProfessorController _professorController;

        public SubjectDTO Subject { get; set; }
        private Professor? _subjectProfessor;
        public Professor? SubjectProfessor
        {
            get => _subjectProfessor;
            set { _subjectProfessor = value; OnPropertyChanged(); OnPropertyChanged(nameof(ProfessorName)); OnPropertyChanged(nameof(CanAddProfessor)); OnPropertyChanged(nameof(CanRemoveProfessor)); }
        }

        public string ProfessorName => SubjectProfessor == null ? "" : $"{SubjectProfessor.Name} {SubjectProfessor.Surname}";
        public bool CanAddProfessor => SubjectProfessor == null;
        public bool CanRemoveProfessor => SubjectProfessor != null;

        public UpdateSubject(Subject selected, SubjectController subjectController, ProfessorController professorController)
        {
            InitializeComponent();
            DataContext = this;

            _subjectController = subjectController;
            _professorController = professorController;

            Subject = new SubjectDTO(selected);
            SubjectProfessor = selected.Professor;
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            // Validacija
            var err = Subject.IsValid;
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Mapiranje DTO -> model + profesor
            var model = Subject.ToSubject();
            model.Professor = SubjectProfessor;

            _subjectController.Update(model);
            DialogResult = true;
            Close();
        }

        private void AddProfessor_Click(object sender, RoutedEventArgs e)
        {
            var selector = new ProfessorSelectorWindow(new ProfessorController().All()); // ili koristi _professorController.All()
            // bolje: koristi deljeni kontroler da ostane ista instanca/DAO:
            selector = new ProfessorSelectorWindow(_professorController.All()) { Owner = this };

            if (selector.ShowDialog() == true && selector.SelectedProfessor != null)
            {
                var prof = selector.SelectedProfessor;
                // 1) dodaj predmet profesoru (veza u oba smera)
                _professorController.AddSubject(prof.Id, Subject.ToSubject()); // Subject.Id je postavljen iz DTO-a
                // 2) postavi profesora na predmet
                SubjectProfessor = prof;
                // 3) odmah sačuvaj predmet sa profesorom (opciono; svakako se čuva u SaveChanges)
                var model = Subject.ToSubject();
                model.Professor = prof;
                _subjectController.Update(model);
            }
        }

        private void RemoveProfessor_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectProfessor == null) return;

            var res = MessageBox.Show("Ukloniti profesora sa predmeta?", "Potvrda", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res != MessageBoxResult.Yes) return;

            // 1) ukloni vezu predmet->profesor
            _subjectController.RemoveProfessor(Subject.Id);
            // 2) ukloni predmet iz liste profesora
            _professorController.RemoveSubject(SubjectProfessor.Id, Subject.Id);

            SubjectProfessor = null;
        }

        private void CompareSubjects_Click(object sender, RoutedEventArgs e)
        {
            var selectWindow = new CompareSubjectsSelectorWindow(Subject.Id);
            selectWindow.Owner = this;
            selectWindow.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
