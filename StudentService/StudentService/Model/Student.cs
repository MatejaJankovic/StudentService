using StudentService.Serialization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace StudentService.Model
{
    public enum StatusFinance { BUDGET, SELF_FINANCING }

    public class Student : ISerializable, INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }

        public DateOnly BDate { get; set; }
        public Adress Adress { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Index Index { get; set; }
        public int CurrentYear { get; set; }
        public StatusFinance Status { get; set; }

        private double avgGrade;
        public double AvgGrade
        {
            get => avgGrade;
            set
            {
                if (Math.Abs(avgGrade - value) > double.Epsilon)
                {
                    avgGrade = value;
                    OnPropertyChanged(nameof(AvgGrade));
                }
            }
        }

        private double _totalESPB;
        public double TotalESPB
        {
            get => _totalESPB;
            set
            {
                if (Math.Abs(_totalESPB - value) > double.Epsilon)
                {
                    _totalESPB = value;
                    OnPropertyChanged(nameof(TotalESPB));
                }
            }
        }

        private ObservableCollection<Grade> _passedExams;
        public ObservableCollection<Grade> PassedExams
        {
            get => _passedExams;
            set
            {
                if (_passedExams == value) return;

                if (_passedExams != null)
                    _passedExams.CollectionChanged -= PassedExams_CollectionChanged;

                _passedExams = value ?? new ObservableCollection<Grade>();
                _passedExams.CollectionChanged += PassedExams_CollectionChanged;

                RecalculateAvgGrade();
                RecalculateTotalESPB();
            }
        }

        public List<FailedExam> FailedExams { get; set; }

        public Student()
        {
            PassedExams = new ObservableCollection<Grade>();
            FailedExams = new List<FailedExam>();
        }

        public Student(string surname,
                       string name,
                       DateOnly dt,
                       Adress adress,
                       string phone,
                       string email,
                       Index index,
                       int year,
                       StatusFinance status)
            : this()
        {
            Surname = surname;
            Name = name;
            BDate = dt;
            Adress = adress;
            PhoneNumber = phone;
            Email = email;
            Index = index;
            CurrentYear = year;
            Status = status;
            AvgGrade = 0;
        }

        public void RecalculateAvgGrade()
        {
            AvgGrade = (PassedExams == null || PassedExams.Count == 0)
                ? 0
                : PassedExams.Average(g => g.ValueOfGrade);
        }

        public void RecalculateTotalESPB()
        {
            TotalESPB = PassedExams?.Sum(g => g.Subject?.Espb ?? 0) ?? 0;
        }

        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                Surname ?? "",
                Name ?? "",
                BDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                Adress?.Id.ToString() ?? "",
                PhoneNumber ?? "",
                Email ?? "",
                Index?.ToString() ?? "",
                CurrentYear.ToString(CultureInfo.InvariantCulture),
                Status.ToString(),
                AvgGrade.ToString(CultureInfo.InvariantCulture)
            };
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 11)
                throw new ArgumentException("Invalid CSV for Student");

            Id = int.Parse(values[0]);
            Surname = values[1];
            Name = values[2];

            var rawDate = values[3]?.Trim() ?? "";
            if (!DateOnly.TryParseExact(rawDate,
                                        new[] { "yyyy-MM-dd", "dd.MM.yyyy.", "d.M.yyyy." },
                                        CultureInfo.InvariantCulture,
                                        DateTimeStyles.None,
                                        out var parsed))
            {
                parsed = DateOnly.Parse(values[3]);
            }
            BDate = parsed;

            Adress = new Adress { Id = int.Parse(values[4]) };
            PhoneNumber = values[5];
            Email = values[6];

            Index = Index.Parse(values[7]);

            CurrentYear = int.Parse(values[8]);

            Status = (StatusFinance)Enum.Parse(typeof(StatusFinance), values[9]);

            var avgRaw = values[10]?.Trim() ?? "0";
            if (!double.TryParse(avgRaw, NumberStyles.Any, CultureInfo.InvariantCulture, out var avg))
            {
                var sr = CultureInfo.GetCultureInfo("sr-RS");
                double.TryParse(avgRaw, NumberStyles.Any, sr, out avg);
            }
            AvgGrade = avg;

            PassedExams = new ObservableCollection<Grade>();
            FailedExams = new List<FailedExam>();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private void PassedExams_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RecalculateAvgGrade();
            RecalculateTotalESPB();
        }
    }
}
