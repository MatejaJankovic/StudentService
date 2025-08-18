using System;
using System.Linq;
using StudentService.Controllers;

namespace StudentService.View
{
    public class DepartmentConsoleView
    {
        private readonly DepartmentController _depController;

        public DepartmentConsoleView(DepartmentController dc)
        {
            _depController = dc;
        }

        public void Run()
        {
            Console.Clear();
            ConsoleHelpers.Title("Departments");
            var all = _depController.All();

            ConsoleHelpers.Info($"Count: {all.Count()}");
            Console.WriteLine("-----------------------------------------------------------");
            Console.WriteLine("{0,-8} | {1,-28} | {2}", "Code", "Name", "Boss");
            Console.WriteLine("-----------------------------------------------------------");
            foreach (var d in all)
            {
                var boss = d.DepartmentBoss != null ? $"{d.DepartmentBoss.Name} {d.DepartmentBoss.Surname}" : "-";
                Console.WriteLine("{0,-8} | {1,-28} | {2}", d.DepartmentID, d.DepartmentName, boss);
            }
            ConsoleHelpers.Pause();
        }
    }
}
