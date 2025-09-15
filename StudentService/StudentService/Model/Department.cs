using StudentService.Serialization;

namespace StudentService.Model
{
    public class Department : ISerializable
    {
        public int Id { get; set; }
        public string DepartmentID { get; set; } = "";
        public string DepartmentName { get; set; } = "";
        public List<Professor> professors { get; set; } = new();
        public int? DepartmentBossIdPlaceholder { get; private set; }
        public Professor? DepartmentBoss { get; set; }

        public Department() { }
        public Department(string departmentID, string departmentName)
        { DepartmentID = departmentID; DepartmentName = departmentName; }

        public void FromCSV(string[] v)
        {
            Id = int.Parse(v[0]);
            DepartmentID = v[1];
            DepartmentName = v[2];

            string bossIdRaw = v.Length > 3 ? v[3] : "";
            if (string.IsNullOrWhiteSpace(bossIdRaw))
            { DepartmentBoss = null; DepartmentBossIdPlaceholder = null; }
            else
            { DepartmentBossIdPlaceholder = int.Parse(bossIdRaw); }
        }

        public string[] ToCSV() => new[]
        {
            Id.ToString(),
            DepartmentID,
            DepartmentName,
            DepartmentBoss != null ? DepartmentBoss.Id.ToString() : ""
        };

        public void ResolveDepartmentBoss(List<Professor> allProfessors)
        {
            if (DepartmentBoss != null)
            {
                DepartmentBossIdPlaceholder = DepartmentBoss.Id;
                return;
            }

            if (DepartmentBossIdPlaceholder.HasValue)
                DepartmentBoss = allProfessors.FirstOrDefault(p => p.Id == DepartmentBossIdPlaceholder.Value);
        }
    }
}
