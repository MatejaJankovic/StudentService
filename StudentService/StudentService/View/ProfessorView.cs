using System;
using System.Linq;
using StudentService.Controllers;

namespace StudentService.View
{
    public class ProfessorConsoleView
    {
        private readonly ProfessorController _profController;

        public ProfessorConsoleView(ProfessorController pc)
        {
            _profController = pc;
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                ConsoleHelpers.Title("Professors");
                Console.WriteLine("1) List all");
                Console.WriteLine("2) Search (name/surname/email/title)");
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
            var all = _profController.All();
            ConsoleHelpers.Info($"Count: {all.Count()}");

            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine("{0,-12} | {1,-12} | {2,-18} | {3,-18}",
                "Title", "Years", "Name", "Email");
            Console.WriteLine("---------------------------------------------------------------");
            foreach (var p in all)
            {
                Console.WriteLine("{0,-12} | {1,-12} | {2,-18} | {3,-18}",
                    p.Title ?? "", p.YearsOfService, $"{p.Name} {p.Surname}", p.Email ?? "");
            }
            ConsoleHelpers.Pause();
        }

        private void Search()
        {
            Console.Clear();
            var q = ConsoleHelpers.Prompt("Query:");
            var low = q.ToLowerInvariant();
            var filtered = _profController.All().Where(p =>
                (p.Name ?? "").ToLowerInvariant().Contains(low) ||
                (p.Surname ?? "").ToLowerInvariant().Contains(low) ||
                (p.Email ?? "").ToLowerInvariant().Contains(low) ||
                (p.Title ?? "").ToLowerInvariant().Contains(low));

            foreach (var p in filtered)
            {
                Console.WriteLine($"{p.Name} {p.Surname} | {p.Title} | {p.Email}");
            }
            ConsoleHelpers.Pause();
        }
    }
}
