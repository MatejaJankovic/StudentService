using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

    public static string SafeInputString(string inputName)
    {
        string rawInput = System.Console.ReadLine() ?? string.Empty;

        while (rawInput == string.Empty)
        {
            System.Console.WriteLine($"Not a valid {inputName}. Try again: ");
            rawInput = System.Console.ReadLine() ?? string.Empty;
        }

        return rawInput;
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
    public static DateOnly SafeInputDate()
    {
        DateOnly input;
        string[] formats = { "d.M.yyyy.", "dd.MM.yyyy." };
        var serbianCulture = new CultureInfo("sr-Latn-RS");

        //Iz zvanicne C# dokumentacije
        string rawInput = System.Console.ReadLine() ?? string.Empty;
        while (!DateOnly.TryParseExact(
                rawInput,
                formats,
                serbianCulture,
                DateTimeStyles.None,
                out input))
        {
            System.Console.WriteLine("Not a valid date, try again (dd.MM.yyyy.): ");

            rawInput = System.Console.ReadLine() ?? string.Empty;
        }

        return input;
    }

    public static DateOnly SafeParseDate(string s) { 
        string parseFormat = "dd.MM.yyyy.";
        var serbianCulture = new CultureInfo("sr-Latn-RS");
        //CultureInfo invariantCulture = CultureInfo.InvariantCulture;
        try
        {
            DateOnly parsedDate = DateOnly.ParseExact(s, parseFormat, serbianCulture);
            return parsedDate;
        }
        catch (FormatException)
        {
            throw new ArgumentException("Nevalidan ulazni format datuma.");
        }
    }

    public static string SafePrintDate(DateOnly d) {
        var serbianCulture = new CultureInfo("sr-Latn-RS");
        return d.ToString("dd.MM.yyyy.", serbianCulture);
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