using StudentService.Serialization;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace StudentService.Model
{
    public class Student : ISerializable, INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Surname { get; set; } = "";
        public string Name { get; set; } = "";
        public DateOnly BDate { get; set; }
        public Address Address { get; set; } = new();
        public string PhoneNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public Index Index { get; set; } = new();
        public int CurrentYear { get; set; }
        public StatusFinance Status { get; set; }

        private double avgGrade;
        public double AvgGrade
        {
            get => avgGrade;
            set { if (avgGrade != value) { avgGrade = value; OnPropertyChanged(nameof(AvgGrade)); } }
        }

        private double _totalESPB;
        public double TotalESPB
        {
            get => _totalESPB;
            set { if (_totalESPB != value) { _totalESPB = value; OnPropertyChanged(nameof(TotalESPB)); } }
        }

        private ObservableCollection<Grade> _passedExams;
        public ObservableCollection<Grade> PassedExams
        {
            get => _passedExams;
            set
            {
                if (_passedExams != value)
                {
                    if (_passedExams != null) _passedExams.CollectionChanged -= PassedExams_CollectionChanged;
                    _passedExams = value;
                    if (_passedExams != null) _passedExams.CollectionChanged += PassedExams_CollectionChanged;
                    RecalculateAvgGrade();
                    RecalculateTotalESPB();
                }
            }
        }

        public List<FailedExam> FailedExams { get; set; } = new();

        public Student()
        {
            PassedExams = new ObservableCollection<Grade>();
            FailedExams = new List<FailedExam>();
            PassedExams.CollectionChanged += (s, e) => RecalculateAvgGrade();
        }

        public Student(string surname, string name, DateOnly dt, Address address, string phone, string email,
                       Index index, int year, StatusFinance status) : this()
        {
            Surname = surname; Name = name; BDate = dt; Address = address; PhoneNumber = phone; Email = email;
            Index = index; CurrentYear = year; Status = status; AvgGrade = 0;
        }

        public void RecalculateAvgGrade()
        {
            if (PassedExams.Count == 0) { AvgGrade = 0; return; }
            AvgGrade = PassedExams.Average(g => g.ValueOfGrade);
        }

        public void RecalculateTotalESPB() => TotalESPB = PassedExams.Sum(g => g.Subject?.Espb ?? 0);

        public string[] ToCSV() => new[]
        {
            Id.ToString(),
            Surname,
            Name,
            BDate.ToString("yyyy-MM-dd"),
            Address.Id.ToString(),
            PhoneNumber,
            Email,
            Index.ToString(),
            CurrentYear.ToString(),
            Status.ToString(),
            AvgGrade.ToString(System.Globalization.CultureInfo.InvariantCulture)
        };

        public void FromCSV(string[] v)
        {
            Id = int.Parse(v[0]);
            Surname = v[1];
            Name = v[2];
            BDate = DateOnly.ParseExact(v[3], "yyyy-MM-dd", null);
            Address = new Address { Id = int.Parse(v[4]) };
            PhoneNumber = v[5];
            Email = v[6];
            Index = Index.Parse(v[7]);
            CurrentYear = int.Parse(v[8]);
            Status = (StatusFinance)Enum.Parse(typeof(StatusFinance), v[9]);
            AvgGrade = double.Parse(v[10].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

            PassedExams = new ObservableCollection<Grade>();
            FailedExams = new List<FailedExam>();
            PassedExams.CollectionChanged += (s, e) => RecalculateAvgGrade();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void PassedExams_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        { RecalculateAvgGrade(); RecalculateTotalESPB(); }
    }
}
