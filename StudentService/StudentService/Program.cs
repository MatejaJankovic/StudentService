// See https://aka.ms/new-console-template for more information
using StudentService.Console;
using StudentService.DAO;

namespace StudentService;

class Program
{
    static void Main()
    {
        StudentDAO students = new StudentDAO();
        ProfessorDAO professors = new ProfessorDAO();
        SubjectDAO subjects = new SubjectDAO();

        ConsoleView view = new ConsoleView(students, professors, subjects);
        view.RunMenu();
    }
}