using System;
using System.Linq.Expressions;
using static System.Console;

namespace Arguments
{
    class Program
    {
        static void Main(string[] args)
        {
            WriteLine($"There are {args.Length} arguments.");
            foreach (string arg in args)
            {
                WriteLine(arg);
            }
            if (args.Length < 3)
            {
                WriteLine("try again");
                return;
            }
            ForegroundColor = (ConsoleColor)Enum.Parse(enumType:
            typeof(ConsoleColor),
            value: args[1], ignoreCase: true);
            try
            {
                CursorSize = int.Parse(args[2]);
            }
            catch (PlatformNotSupportedException)
            {
                WriteLine("TRY APPLE");
            }
        }
    }
} 