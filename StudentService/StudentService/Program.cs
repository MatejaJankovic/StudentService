// See https://aka.ms/new-console-template for more information
using StudentService.Controller;
using StudentService.Model.DAO;

namespace StudentService;

class Program
{
    static void Main()
    {
        StudentDAO students = new StudentDAO();
        ProfessorDAO professors = new ProfessorDAO();
        SubjectDAO subjects = new SubjectDAO();
        subjects.SetProfessorDAO(professors);
        professors.SetSubjectDAO(subjects);
        //mozda try catch
        DepartmentDAO departments = new DepartmentDAO();
        IndexDAO indexes = new IndexDAO();
        AddressDAO addresses = new AddressDAO();
        GradeDAO grades = new GradeDAO();

        ConsoleView view = new ConsoleView(students, professors, subjects, departments, indexes, addresses, grades);
        view.RunMenu();
    }
}