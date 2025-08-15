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
        public Address Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Index Index { get; set; }
        public int CurrentYear { get; set; }
        public StatusFinance Status { get; set; }

        private double _avgGrade;
        public double AvgGrade
        {
            get => _avgGrade;
            set
            {
                if (Math.Abs(_avgGrade - value) > double.Epsilon)
                {
                    _avgGrade = value;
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
                if (!ReferenceEquals(_passedExams, value))
                {
                    if (_passedExams != null)
                        _passedExams.CollectionChanged -= PassedExams_CollectionChanged;

                    _passedExams = value ?? new ObservableCollection<Grade>();
                    _passedExams.CollectionChanged += PassedExams_CollectionChanged;

                    RecalculateAvgGrade();
                    RecalculateTotalESPB();
                }
            }
        }

        public List<FailedExam> FailedExams { get; set; }

        public Student()
        {
            PassedExams = new ObservableCollection<Grade>();
            FailedExams = new List<FailedExam>();
            PassedExams.CollectionChanged += PassedExams_CollectionChanged;
        }

        public Student(
            string surname,
            string name,
            DateOnly birthDate,
            Address address,
            string phone,
            string email,
            Index index,
            int currentYear,
            StatusFinance status) : this()
        {
            Surname = surname;
            Name = name;
            BDate = birthDate;
            Address = address;
            PhoneNumber = phone;
            Email = email;
            Index = index;
            CurrentYear = currentYear;
            Status = status;
            AvgGrade = 0;
        }

        private void PassedExams_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RecalculateAvgGrade();
            RecalculateTotalESPB();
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
                Address?.Id.ToString() ?? "0",
                PhoneNumber ?? "",
                Email ?? "",
                Index?.ToString() ?? "",
                CurrentYear.ToString(),
                Status == StatusFinance.BUDGET ? "B" : "S",
                AvgGrade > 0 ? AvgGrade.ToString(CultureInfo.InvariantCulture) : "" 
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0], CultureInfo.InvariantCulture);
            Surname = values[1];
            Name = values[2];
            BDate = DateOnly.ParseExact(values[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Address = new Address { Id = int.Parse(values[4], CultureInfo.InvariantCulture) };
            PhoneNumber = values[5];
            Email = values[6];
            Index = Index.Parse(values[7]);                
            CurrentYear = int.Parse(values[8], CultureInfo.InvariantCulture);
            Status = (values[9] == "B") ? StatusFinance.BUDGET : StatusFinance.SELF_FINANCING;

            if (values.Length > 10 &&
                double.TryParse(values[10], NumberStyles.Any, CultureInfo.InvariantCulture, out var avg))
                AvgGrade = avg;
            else
                AvgGrade = 0;

            PassedExams = new ObservableCollection<Grade>();
            FailedExams = new List<FailedExam>();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
