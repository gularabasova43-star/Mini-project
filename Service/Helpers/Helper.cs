using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public static class Helper
    {
        public static void WriteConsole(ConsoleColor color,string text)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
        public static string ReadOnlyLetters(string text)
        {
            while (true)
            {
                Console.Write($"{text}: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    WriteConsole(ConsoleColor.Red, "Boş daxil edile bilmez, yeniden yaz!");
                    continue;
                }

                bool hasDigit = false;

                foreach (char c in input)
                {
                    if (char.IsDigit(c))
                    {
                        hasDigit = true;
                        break;
                    }
                }

                if (hasDigit)
                {
                    WriteConsole(ConsoleColor.Red, "Ad və soyadda reqem ola bilmez, yeniden yaz!");
                }
                else
                {
                    return input;
                }
            }
        }
    }
}
