using System;
using System.Linq;
using StudentService.Controllers;

namespace StudentService.View
{
    public class SubjectConsoleView
    {
        private readonly SubjectController _subjectController;

        public SubjectConsoleView(SubjectController sc)
        {
            _subjectController = sc;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelpers.Title("Subjects");
                Console.WriteLine("1) List all");
                Console.WriteLine("2) Search by name/code");
                Console.WriteLine("0) Back");
                Console.Write("> ");
                var key = Console.ReadLine();

                if (key == "1") ListAll();
                else if (key == "2") Search();
                else if (key == "0" || string.IsNullOrWhiteSpace(key)) break;
            }
        }

        private void ListAll()
        {
            Console.Clear();
            var all = _subjectController.All();
            ConsoleHelpers.Info($"Count: {all.Count()}");

            Console.WriteLine("---------------------------------------------------------------------------------");
            Console.WriteLine("{0,-8} | {1,-35} | {2,-6} | {3,-6} | {4}",
                "Code", "Name", "ESPB", "Year", "Professor");
            Console.WriteLine("---------------------------------------------------------------------------------");
            foreach (var s in all)
            {
                var prof = s.Professor != null ? $"{s.Professor.Name} {s.Professor.Surname}" : "-";
                Console.WriteLine("{0,-8} | {1,-35} | {2,-6} | {3,-6} | {4}",
                    s.id, s.Name, s.Espb, s.YearOfStudy, prof);
            }
            ConsoleHelpers.Pause();
        }

        private void Search()
        {
            Console.Clear();
            var q = ConsoleHelpers.Prompt("Query:");
            var low = q.ToLowerInvariant();
            var filtered = _subjectController.All().Where(s =>
                (s.Name ?? "").ToLowerInvariant().Contains(low) ||
                (s.id ?? "").ToLowerInvariant().Contains(low));

            foreach (var s in filtered)
            {
                Console.WriteLine($"{s.id,-8} | {s.Name}");
            }
            ConsoleHelpers.Pause();
        }
    }
}
