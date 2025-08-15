using System;
using System.Text.RegularExpressions;
using StudentService.Serialization;

namespace StudentService.Model
{
    public class Index : ISerializable
    {
        public int Id { get; set; }
        public string IndexId { get; set; } = "";
        public int IndexNum { get; set; }
        public int IndexYear { get; set; }

        public override string ToString() => $"{IndexId}-{IndexNum}/{IndexYear}";

        public static Index Parse(string v)
        {
            if (string.IsNullOrWhiteSpace(v)) throw new ArgumentException("Index empty.");

            var mDash = Regex.Match(v, @"^(?<id>[A-Za-z]+)-(?<num>\d{1,3})/(?<year>\d{4})$");
            if (mDash.Success)
            {
                return new Index
                {
                    IndexId = mDash.Groups["id"].Value,
                    IndexNum = int.Parse(mDash.Groups["num"].Value),
                    IndexYear = int.Parse(mDash.Groups["year"].Value)
                };
            }

            var mSlash = Regex.Match(v, @"^(?<id>[A-Za-z]+)/(?<num>\d{1,3})/(?<year>\d{4})$");
            if (mSlash.Success)
            {
                return new Index
                {
                    IndexId = mSlash.Groups["id"].Value,
                    IndexNum = int.Parse(mSlash.Groups["num"].Value),
                    IndexYear = int.Parse(mSlash.Groups["year"].Value)
                };
            }

            throw new ArgumentException($"Invalid index format: {v}");
        }

        public string[] ToCSV()
        {
            return new[]
            {
                Id.ToString(),
                ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            if (values.Length < 2) throw new ArgumentException("Index CSV expects 2 fields.");
            Id = int.Parse(values[0]);
            var parsed = Parse(values[1]);
            IndexId = parsed.IndexId;
            IndexNum = parsed.IndexNum;
            IndexYear = parsed.IndexYear;
        }
    }
}
