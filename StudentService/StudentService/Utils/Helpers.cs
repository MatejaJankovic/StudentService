using System;
using System.Globalization;

namespace StudentService.Utils
{
    public static class Helpers
    {
        public static void NotFound(string what = "Entity")
            => Console.WriteLine($"{what} not found.");

        public static int ReadInt(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                var s = Console.ReadLine();
                if (int.TryParse(s, out var v)) return v;
                Console.WriteLine("Invalid integer. Try again.");
            }
        }

        public static string ReadRequired(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                var s = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("Value required.");
            }
        }

        public static string ReadOptional(string label, string current)
        {
            Console.Write($"{label} [{current}]: ");
            var s = Console.ReadLine();
            return string.IsNullOrEmpty(s) ? current : s!;
        }

        public static DateOnly ReadDate(string label)
        {
            while (true)
            {
                Console.Write($"{label}: ");
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s) &&
                    DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                    return d;

                Console.WriteLine("Invalid date. Expected yyyy-MM-dd.");
            }
        }

        public static T Require<T>(string idLabel, Func<int, T?> findById) where T : class
        {
            while (true)
            {
                var id = ReadInt(idLabel);
                var entity = findById(id);
                if (entity != null) return entity;
                Console.WriteLine($"{typeof(T).Name} with Id={id} not found. Try again.");
            }
        }
    }
}
