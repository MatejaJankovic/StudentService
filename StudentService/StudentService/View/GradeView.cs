using System;
using System.Linq;
using StudentService.Controllers;

namespace StudentService.View
{
    public class GradeConsoleView
    {
        private readonly GradeController _gradeController;

        public GradeConsoleView(GradeController gc)
        {
            _gradeController = gc;
        }

        public void Run()
        {
            Console.Clear();
            ConsoleHelpers.Title("Grades");
            var all = _gradeController.All();

            ConsoleHelpers.Info($"Count: {all.Count()}");
            Console.WriteLine("--------------------------------------------------------------------------------");
            Console.WriteLine("{0,-12} | {1,-10} | {2,-3} | {3,-12}",
                "Student", "Subject", "G", "Date");
            Console.WriteLine("--------------------------------------------------------------------------------");

            foreach (var g in all)
            {
                var student = g.Student?.Index?.ToString() ?? g.Student?.Id.ToString() ?? "-";
                var subj = g.Subject?.id ?? g.Subject?.Name ?? "-";
                Console.WriteLine("{0,-12} | {1,-10} | {2,-3} | {3,-12}",
                    student, subj, g.ValueOfGrade, g.ExamDate.ToString("d.M.yyyy."));
            }
            ConsoleHelpers.Pause();
        }
    }
}
