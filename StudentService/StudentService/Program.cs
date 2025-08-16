using System;
using StudentService.Controllers;

namespace StudentService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var studentCtrl = new StudentController();
            var professorCtrl = new ProfessorController();
            var subjectCtrl = new SubjectController();

            Console.WriteLine($"Students:   {studentCtrl.All().Count}");
            Console.WriteLine($"Professors: {professorCtrl.All().Count}");
            Console.WriteLine($"Subjects:   {subjectCtrl.All().Count}");
        }
    }
}
