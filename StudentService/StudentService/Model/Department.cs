using StudentService.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentService.Model
{
    public class Department : ISerializable
    {
        public int Id { get; set; }
        public string DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public List<Professor> professors { get; set; }
        public int? DepartmentBossIdPlaceholder { get; private set; }
        public Professor DepartmentBoss { get; set; }

        public Department()
        {
            professors = new List<Professor>();
        }

        public Department(string departmentID, string departmentName)
        {
            DepartmentID = departmentID;
            DepartmentName = departmentName;
            professors = new List<Professor>();
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 4)
                throw new ArgumentException("Invalid CSV for Department");

            Id = int.Parse(values[0]);
            DepartmentID = values[1];
            DepartmentName = values[2];

            string bossIdRaw = values[3];
            if (string.IsNullOrWhiteSpace(bossIdRaw))
            {
                DepartmentBoss = null;
                DepartmentBossIdPlaceholder = null;
            }
            else
            {
                DepartmentBossIdPlaceholder = int.Parse(bossIdRaw);
            }
        }

        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                DepartmentID ?? "",
                DepartmentName ?? "",
                DepartmentBoss != null ? DepartmentBoss.Id.ToString() : ""
            };
        }

        public void ResolveDepartmentBoss(List<Professor> allProfessors)
        {
            if (DepartmentBossIdPlaceholder.HasValue)
            {
                DepartmentBoss = allProfessors.FirstOrDefault(p => p.Id == DepartmentBossIdPlaceholder.Value);
            }
        }
    }
}
