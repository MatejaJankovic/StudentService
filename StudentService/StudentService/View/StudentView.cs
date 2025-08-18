using System;
using System.Linq;
using System.Collections.Generic;
using StudentService.Controllers;
using StudentService.Model;

namespace StudentService.View
{
    public class StudentConsoleView
    {
        private readonly StudentController _studentController;

        public StudentConsoleView(StudentController sc)
        {
            _studentController = sc;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelpers.Title("Students");
                Console.WriteLine("1) List all");
                Console.WriteLine("2) Search (surname, name, index)");
                Console.WriteLine("3) Sort (Name/Surname/Index)");
                Console.WriteLine("0) Back");
                Console.Write("> ");
                var key = Console.ReadLine();

                if (key == "1") ListAll();
                else if (key == "2") Search();
                else if (key == "3") Sort();
                else if (key == "0" || string.IsNullOrWhiteSpace(key)) break;
            }
        }

        private void ListAll()
        {
            Console.Clear();
            var all = _studentController.All();
            if (!all.Any())
            {
                ConsoleHelpers.Warn("No students.");
                ConsoleHelpers.Pause();
                return;
            }

            ConsoleHelpers.Info($"Count: {all.Count()}");
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine("{0,-12} | {1,-12} | {2,-12} | {3,-4} | {4,-1} | {5,-5}",
                "Index", "Name", "Surname", "Year", "S/B", "Avg");
            Console.WriteLine("--------------------------------------------------------------------------------");
            foreach (var s in all)
            {
                var st = s.Status == StatusFinance.BUDGET ? "B" : "S";
                Console.WriteLine("{0,-12} | {1,-12} | {2,-12} | {3,-4} | {4,-1} | {5,-5:F2}",
                    s.Index?.ToString() ?? "", s.Name, s.Surname, s.CurrentYear, st, s.AvgGrade);
            }
            ConsoleHelpers.Pause();
        }

        private void Search()
        {
            Console.Clear();
            ConsoleHelpers.Title("Search students");
            var q = ConsoleHelpers.Prompt("Enter query (supports partial match on Surname/Name/Index):");
            var lower = q.ToLowerInvariant();

            var filtered = _studentController.All()
                .Where(s =>
                    (s.Surname ?? "").ToLowerInvariant().Contains(lower) ||
                    (s.Name ?? "").ToLowerInvariant().Contains(lower) ||
                    (s.Index?.ToString() ?? "").ToLowerInvariant().Contains(lower))
                .ToList();

            ConsoleHelpers.Info($"Matches: {filtered.Count}");
            foreach (var s in filtered)
            {
                Console.WriteLine($"{s.Index,-12} | {s.Name} {s.Surname} | Year: {s.CurrentYear} | Avg: {s.AvgGrade:F2}");
            }
            ConsoleHelpers.Pause();
        }

        private void Sort()
        {
            Console.Clear();
            ConsoleHelpers.Title("Sort students");
            Console.WriteLine("1) By Name (A→Z)");
            Console.WriteLine("2) By Surname (A→Z)");
            Console.WriteLine("3) By Index (A→Z)");
            Console.Write("> ");
            var key = Console.ReadLine();

            var all = _studentController.All().ToList();
            List<Student> sorted = all;

            if (key == "1")
                sorted = all.OrderBy(s => s.Name).ThenBy(s => s.Surname).ToList();
            else if (key == "2")
                sorted = all.OrderBy(s => s.Surname).ThenBy(s => s.Name).ToList();
            else if (key == "3")
                sorted = all.OrderBy(s => s.Index?.ToString()).ToList();

            foreach (var s in sorted)
            {
                Console.WriteLine($"{s.Index,-12} | {s.Name} {s.Surname}");
            }
            ConsoleHelpers.Pause();
        }
    }
}
