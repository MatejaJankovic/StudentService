using System;
using System.Linq;
using StudentService.Controllers;

namespace StudentService.View
{
    public class FailedExamConsoleView
    {
        private readonly FailedExamController _fec;

        public FailedExamConsoleView(FailedExamController fec)
        {
            _fec = fec;
        }

        public void Run()
        {
            Console.Clear();
            ConsoleHelpers.Title("Failed exams");
            var all = _fec.All();

            ConsoleHelpers.Info($"Count: {all.Count()}");
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine("{0,-12} | {1,-10}", "Student", "Subject");
            Console.WriteLine("-------------------------------------------------");
            foreach (var f in all)
            {
                var student = f.Student?.Index?.ToString() ?? f.Student?.Id.ToString() ?? "-";
                var subj = f.Subject?.id ?? f.Subject?.Name ?? "-";
                Console.WriteLine("{0,-12} | {1,-10}", student, subj);
            }
            ConsoleHelpers.Pause();
        }
    }
}
