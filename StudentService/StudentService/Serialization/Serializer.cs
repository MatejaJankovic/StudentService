using System.Text;

namespace StudentService.Serialization
{
    // Generički (de)serializer za linijski "CSV" format sa delimiterom '|'
    class Serializer<T> where T : ISerializable, new()
    {
        private const char Delimiter = '|';

        public string ToCSV(List<T> objects)
        {
            var sb = new StringBuilder();

            foreach (ISerializable obj in objects)
            {
                string line = string.Join(Delimiter, obj.ToCSV());
                sb.AppendLine(line);
            }

            return sb.ToString();
        }

        public List<T> FromCSV(IEnumerable<string> lines)
        {
            var objects = new List<T>();

            foreach (string raw in lines)
            {
                var line = raw?.TrimEnd();
                if (string.IsNullOrWhiteSpace(line)) continue; // preskoči prazne redove

                string[] csvValues = line.Split(Delimiter);
                var obj = new T();
                obj.FromCSV(csvValues);
                objects.Add(obj);
            }

            return objects;
        }
    }
}
