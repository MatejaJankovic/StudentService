using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentService.DAO;
using StudentService.Model;

namespace StudentService.Console;
static class ConsoleViewUtils
{
    public static int SafeInputInt()
    {
        int input;

        string rawInput = System.Console.ReadLine() ?? string.Empty;

        while (!int.TryParse(rawInput, out input))
        {
            System.Console.WriteLine("Not a valid number, try again: ");

            rawInput = System.Console.ReadLine() ?? string.Empty;
        }

        return input;
    }

    public static int SafeInputYearOfStudy()
    {
        int input;

        string rawInput = System.Console.ReadLine() ?? string.Empty;

        while (!int.TryParse(rawInput, out input) || input < 1 || input > 4)
        {
            System.Console.WriteLine("Not a valid year of study, try again: ");

            rawInput = System.Console.ReadLine() ?? string.Empty;
        }

        return input;
    }
    public static DateTime SafeInputDate()
    {
        DateTime input;
        string[] formats = { "d.M.yyyy.", "dd.MM.yyyy." };

        //Iz zvanicne C# dokumentacije
        string rawInput = System.Console.ReadLine() ?? string.Empty;
        while (!DateTime.TryParseExact(
                rawInput,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out input))
        {
            System.Console.WriteLine("Not a valid date, try again (dd.MM.yyyy.): ");

            rawInput = System.Console.ReadLine() ?? string.Empty;
        }

        return input;
    }
    public static Semester SafeInputSemester()
    {
        Semester semestar;

        string rawInput = System.Console.ReadLine() ?? string.Empty;

        if (rawInput == "W" || rawInput == "winter" || rawInput == "w")
            rawInput = "WINTER";
        if (rawInput == "S" || rawInput == "summer" || rawInput == "s")
            rawInput = "SUMMER";

        while (!Enum.TryParse(rawInput, true, out semestar))
        {
            System.Console.WriteLine("Not a valid semester, try again: ");

            rawInput = System.Console.ReadLine() ?? string.Empty;
        }

        return semestar;
    }

    public static FinancingStatus SafeInputFinance()
    {
        FinancingStatus stat = 0;

        string rawInput = System.Console.ReadLine() ?? string.Empty;

        if (rawInput == "BUDZET" || rawInput == "budzet" || rawInput == "b")
            rawInput = "B";
        if (rawInput == "SAMOFINANSIRANJE" || rawInput == "samofinansiranje" || rawInput == "s")
            rawInput = "S";

        while (!Enum.TryParse(rawInput, true, out stat))
        {
            System.Console.WriteLine("Not a valid financing status, try again: ");

            rawInput = System.Console.ReadLine() ?? string.Empty;
        }

        return stat;
    }
}