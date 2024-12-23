// See https://aka.ms/new-console-template for more information
using StudentService.Controller;
using StudentService.Model.DAO;

namespace StudentService;

class Program
{
    static void Main()
    {
        ConsoleView consoleView = new ConsoleView();
        consoleView.RunMenu();
    }
}