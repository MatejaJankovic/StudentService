using System;
using System.Globalization;

namespace StudentService.View
{
    internal static class ConsoleHelpers
    {
        public static void Title(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void Info(string text)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void Warn(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static void Error(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        public static string Prompt(string label)
        {
            Console.Write(label + " ");
            return (Console.ReadLine() ?? "").Trim();
        }

        public static int PromptInt(string label, int @default = 0)
        {
            Console.Write(label + " ");
            var s = Console.ReadLine();
            return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) ? n : @default;
        }

        public static void Pause()
        {
            ConsoleHelpers.Info("\nPress ENTER to continue...");
            Console.ReadLine();
        }
    }
}
