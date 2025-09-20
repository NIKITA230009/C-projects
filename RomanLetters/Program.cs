using System;
using System.Collections.Generic;

namespace RomanLetters
{
    public class Solution
    {
        public int ConvertLetters(string s)
        {
            // ИЗМЕНИЛОСЬ: Dictionary<char, int> вместо Dictionary<string, int>
            Dictionary<char, int> roman_chars = new Dictionary<char, int>
            {
                {'I', 1},    // ИЗМЕНИЛОСЬ: 'I' вместо "I"
                {'V', 5},    // одинарные кавычки для char
                {'X', 10},
                {'L', 50},
                {'C', 100},
                {'D', 500},
                {'M', 1000}
            };
            
            int result = 0;
            int prevValue = 0;
            
            for (int i = s.Length - 1; i >= 0; i--)
            {
                char currentChar = s[i];
                
                // ИЗМЕНИЛОСЬ: Проверка ContainsKey работает с char
                if (!roman_chars.ContainsKey(currentChar))
                {
                    throw new ArgumentException($"Invalid Roman numeral: {currentChar}");
                }
                
                int currentValue = roman_chars[currentChar];
                
                if (currentValue < prevValue)
                {
                    result -= currentValue;
                }
                else
                {
                    result += currentValue;
                }
                prevValue = currentValue;
            }
            return result;
        }
    }

    class Program
    {
        static void Main()
        {
            Solution solution = new Solution();
            Console.Write("Enter a Roman numeral: ");
            string input = Console.ReadLine().ToUpper(); // Добавил ToUpper()
            
            try
            {
                int result = solution.ConvertLetters(input);
                Console.WriteLine($"Result: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}