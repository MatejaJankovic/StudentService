using System.Text;

namespace StudentService.Serialization
{
    public class Storage<T> where T : ISerializable, new()
    {
        private readonly string _filePath;
        private readonly Serializer<T> _serializer = new();

        /// <param name="fileName">npr. "students.txt" ili "subjects.txt"</param>
        /// <param name="basePath">opciono: custom root (korisno za testove); default je output folder (.exe)</param>
        public Storage(string fileName, string? basePath = null)
        {
            var baseDir = basePath ?? AppContext.BaseDirectory; // isto kao AppDomain... u ovom scenariju
            var dataDir = Path.Combine(baseDir, "Data");
            Directory.CreateDirectory(dataDir);
            _filePath = Path.Combine(dataDir, fileName);
        }

        public List<T> Load()
        {
            if (!File.Exists(_filePath))
            {
                using var _ = File.Create(_filePath);
                return new List<T>();
            }

            var lines = File.ReadLines(_filePath, Encoding.UTF8);
            return _serializer.FromCSV(lines);
        }

        public void Save(List<T> objects)
        {
            var serialized = _serializer.ToCSV(objects);
            File.WriteAllText(_filePath, serialized, Encoding.UTF8);
        }
    }
}
