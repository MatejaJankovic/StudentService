using System;
using System.Collections.Generic;
using System.IO;

namespace StudentService.Serialization
{
    public class Storage<T> where T : ISerializable, new()
    {
        private readonly string _filePath;

        public Storage(string fileName)
        {
            var baseDir = AppContext.BaseDirectory;            
            var dataDir = Path.Combine(baseDir, "Data");       
            Directory.CreateDirectory(dataDir);                
            _filePath = Path.Combine(dataDir, fileName);

            if (!File.Exists(_filePath))
            {
                using var _ = File.Create(_filePath);
            }
        }

        public List<T> Load()
        {
            var lines = File.ReadLines(_filePath);
            return new Serializer<T>().FromCSV(lines);
        }

        public void Save(List<T> objects)
        {
            var serialized = new Serializer<T>().ToCSV(objects);
            File.WriteAllText(_filePath, serialized);
        }
    }
}
