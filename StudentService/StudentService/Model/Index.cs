namespace StudentService.Model
{
    public class Index
    {
        public int Id { get; set; }
        public string IndexId { get; set; }
        public int IndexNum { get; set; }
        public int IndexYear { get; set; }

        public Index() { }
        public Index(string indexId, int indexNum, int indexYear)
        {
            IndexId = indexId;
            IndexNum = indexNum;
            IndexYear = indexYear;
        }

        public static Index Parse(string v)
        {
            string[] parts = v.Split('/');
            if (parts.Length != 3)
                throw new ArgumentException("Not correct index");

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
            return new[]
            {
                Id.ToString(),
                IndexId ?? "",
                IndexNum.ToString(),
                IndexYear.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            if (values == null || values.Length < 4)
                throw new ArgumentException("Invalid CSV for Index");

            Id = int.Parse(values[0]);
            IndexId = values[1];
            IndexNum = int.Parse(values[2]);
            IndexYear = int.Parse(values[3]);
        }
    }
}
