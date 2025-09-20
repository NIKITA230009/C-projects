using System;
using static System.Console;

namespace function_training
{
    public class Program
    {
        static string Get_Str_From_Number(int number)
        {
            return (number.ToString()) + "th";
        }
        static decimal CalculateTax(decimal amount, string twoLetterRegionCode)
        {
            decimal rate = 0.0M;
            switch (twoLetterRegionCode)
            {
                case "CH": // Швейцария
                    rate = 0.08M;
                    break;
                case "DK": // Дания
                case "NO": // Норвегия
                    rate = 0.25M;
                    break;
                case "GB": // Великобритания
                case "FR": // Франция
                    rate = 0.2M;
                    break;
                case "HU": // Венгрия
                    rate = 0.27M;
                    break;
                case "OR": // Орегон
                case "AK": // Аляска
                case "MT": // Монтана
                    rate = 0.0M;
                    break;
                case "ND": // Северная Дакота
                case "WI": // Висконсин
                case "ME": // Мэриленд
                case "VA": // Вирджиния
                    rate = 0.05M;
                    break;
                case "CA": // Калифорния
                    rate = 0.0825M;
                    break;
                default: // большинство штатов США
                    rate = 0.06M;
                    break;
            }
            return amount * rate;
        }
        static void RunCalculateTax()
        {
            Write("Enter an amount: ");
            string amountInText = ReadLine();
            Write("Enter a two-letter region code: ");
            string region = ReadLine();
            if (decimal.TryParse(amountInText, out decimal amount))
            {
                decimal taxToPay = CalculateTax(amount, region);
                WriteLine($"You must pay {taxToPay} in sales tax.");
            }
            else
            {
                WriteLine("You did not enter a valid amount!");
            }
        }
        static void time_table_get(byte number)
        {
            WriteLine($"this is table for number {number}");
            for (int i = 1; i <= 12; i++)
            {
                WriteLine($"{i}*{number} = {i * number}");
            }
        }
        static void RunTables()
        {
            bool isNumber;
            do
            {
                Write("Enter a number between: 0 and 255: ");

                isNumber = byte.TryParse(ReadLine(), out byte number);

                if (isNumber)
                {
                    time_table_get(number);
                }
                else
                {
                    WriteLine("Number is not valid");
                }
            }
            while (isNumber);
        }
        static int Factorial(int number)
        {
            if (number < 1)
            {
                return 0;
            }
            else if (number == 1)
            {
                return 1;
            }
            else
            {
                checked
                {
                    return number * Factorial(number - 1);
                }
            }
        }
        /// <summary>
        /// функция для работы с факториалами числе от 1 до 15
        /// </summary>
        static void RunFactorial()
        {
            for (int i = 1; i < 15; i++)
            {
                try
                {
                    WriteLine($"{i}! = {Factorial(i):N0}");
                }
                catch (System.OverflowException)
                {
                    WriteLine("number is too big");
                }
            }
        }
        static int FibImperative(int term)
        {
            if (term == 1)
            {
                return 0;
            }
            else if (term == 2)
            {
                return 1;
            }
            else
            {
                return FibImperative(term - 1) + FibImperative(term - 2);
            }
        }
        static void RunFib()
        {
            for (int i = 1; i <= 30; i++)
            {
                WriteLine("The {0} term of sequence is {1:N0}.",
                arg0: i,
                arg1: FibImperative(term: i));
            }
        }
        static void Main(string[] args)
        {
            // RunTables();
            // RunCalculateTax();
            // string userInput = ReadLine();
            // int.TryParse(userInput, out int number);
            // WriteLine(Get_Str_From_Number(number));
            // RunFactorial();
            RunFib();
        }
            }
        }
