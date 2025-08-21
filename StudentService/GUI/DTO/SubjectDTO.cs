using System;
using System.ComponentModel;
using System.Linq;
using StudentService.Model;

namespace GUI.DTO
{
    public class SubjectDTO : IDataErrorInfo
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty; 
        public int YearOfStudyBinding { get; set; } 
        public int Espb { get; set; }

        public SubjectDTO() { }

        public SubjectDTO(Subject s)
        {
            if (s == null) return;
            Id = s.Id;
            Code = s.id ?? string.Empty;
            Name = s.Name ?? string.Empty;
            Semester = s.Semester ?? string.Empty;
            YearOfStudyBinding = Math.Max(0, s.YearOfStudy - 1);
            Espb = s.Espb;
        }

        public Subject ToSubject()
        {
            return new Subject
            {
                Id = Id,
                id = Code ?? string.Empty,
                Name = Name ?? string.Empty,
                Semester = Semester ?? string.Empty,
                YearOfStudy = YearOfStudyBinding + 1,
                Espb = Espb
            };
        }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Code):
                        return string.IsNullOrWhiteSpace(Code) ? "Code is required." : string.Empty;
                    case nameof(Name):
                        return string.IsNullOrWhiteSpace(Name) ? "Name is required." : string.Empty;
                    case nameof(Semester):
                        return (Semester == "Zimski" || Semester == "Letnji")
                            ? string.Empty : "Choose 'Zimski' or 'Letnji'.";
                    case nameof(Espb):
                        return Espb is >= 1 and <= 60 ? string.Empty : "ESPB must be between 1 and 60.";
                    default:
                        return string.Empty;
                }
            }
        }

        public string IsValid =>
            new[] { nameof(Code), nameof(Name), nameof(Semester), nameof(Espb) }
                .Select(p => this[p])
                .FirstOrDefault(e => !string.IsNullOrEmpty(e)) ?? string.Empty;
    }
}
