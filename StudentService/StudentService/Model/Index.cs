namespace StudentService.Model
{
    public class Index
    {
        public int Id { get; set; }
        public string IndexId { get; set; } = "";
        public int IndexNum { get; set; }
        public int IndexYear { get; set; }

        public Index() { }
        public Index(string indexId, int indexNum, int indexYear)
        { IndexId = indexId; IndexNum = indexNum; IndexYear = indexYear; }

        public static Index Parse(string s)
        {
            var parts = s.Split('/');
            if (parts.Length != 3) throw new ArgumentException("Not correct index");
            return new Index
            {
                IndexId = parts[0],
                IndexNum = int.Parse(parts[1]),
                IndexYear = int.Parse(parts[2])
            };
        }

        public override string ToString() => $"{IndexId}/{IndexNum}/{IndexYear}";

        public string[] ToCSV()
        {
            string merged = $"{IndexId}/{IndexNum}/{IndexYear}";
            return new[] { Id.ToString(), merged };
        }

        public void FromCSV(string[] v)
        {
            Id = int.Parse(v[0]);
            IndexId = v[1];
            IndexNum = int.Parse(v[2]);
            IndexYear = int.Parse(v[3]);
        }
    }
}
