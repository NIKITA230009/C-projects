using System;
using static System.Console;
using System.IO;
using System.Runtime.InteropServices;

namespace IfELseFor
{
    class Program
    {
        static void Main()
        {
            string path = Directory.GetCurrentDirectory();
            string filePath = Path.Combine(path, "file.txt");

            object o = "3";
            int j = 4;
            if (o is int i)
            {
                WriteLine($"{i}X{j}={i * j}");
            }
            else
            {
                WriteLine("ERROR");
            }
        A_label:
            var number = (new Random()).Next(1, 7);
            WriteLine($"My random number is {number}");
            switch (number)
            {
                case 1:
                    WriteLine("One");
                    break;
                case 2:
                    WriteLine("Two");
                    goto case 1;
                case 3:
                case 4:
                    WriteLine("Three or Four");
                    goto case 1;
                case 5:
                    System.Threading.Thread.Sleep(500);
                    goto A_label;
                default:
                    WriteLine("Default");
                    break;

            }

            Write("Press R for readonly or W for write: ");
            ConsoleKeyInfo key = ReadKey();
            WriteLine();

            Stream s = null;

            if (key.Key == ConsoleKey.R)
            {
                s = File.Open(Path.Combine(path, "file.txt"),
                FileMode.OpenOrCreate,
                FileAccess.Read);
            }
            else
            {
                s = File.Open(
                    Path.Combine(path, "file.txt"),
                    FileMode.OpenOrCreate,
                    FileAccess.Write
                );

            }
            string message = string.Empty;
            message = s switch
            {
                FileStream writeableFile when s.CanWrite
                => "I can write to",
                FileStream readOnlyFile
                => "The stream is a read only file",
                MemoryStream ms
                => "The stream is a memory address",
                null
                => "the stream is null",
                _
                => "The stream is some other"
            };

            // switch (s)
            // {
            //     case FileStream writeableFile when s.CanWrite:
            //         message = "The stream is file that i can write to";
            //         break;
            //     case FileStream readOnlyFile:
            //         message = "The stream is a readonly file";
            //         break;
            //     case MemoryStream ms:
            //         message = "The stream is a memmory addresa";
            //         break;
            //     default:
            //         message = "stream is some other type";
            //         break;
            //     case null:
            //         message = "The stream is null";
            //         break;
            // }
            WriteLine(message);
            string password; // объявляем переменную
            int attempts = 0; // исправляем опечатку и инициализируем

            do
            {
                Write("Enter your password: ");
                password = ReadLine();
                attempts += 1; // исправленная опечатка
            }
            while (password != "Pa$$w0rd" && attempts != 10); // убрали пробел, исправили условие

            if (attempts >= 10) // более надежная проверка
            {
                WriteLine("Access has been restricted, contact technical support for further instructions");
            }
            else
            {
                WriteLine("Correct!");
            }
        }
    }
}