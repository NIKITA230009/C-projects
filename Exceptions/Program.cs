using System;
using static System.Console;

namespace Exceptions
{
    class Program
    {
        static void Main(string[] args)
        {

            WriteLine("Введите число от 0 до 255");
            string user_number = ReadLine();
            WriteLine("Введите число от 0 до 255");
            string user_number2 = ReadLine();
            try
            {
                short number = Convert.ToInt16(user_number), number2 = Convert.ToInt16(user_number2);
                if (number2 == 0)
                {
                    throw new DivideByZeroException("Error");
                }
                int result = number / number2;
                WriteLine(result);
            }
            catch (Exception ex)
            {
                WriteLine($"{ex.GetType()} says {ex.Message}");
            }
        }
    }
}