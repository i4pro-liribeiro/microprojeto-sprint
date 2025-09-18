using System;

namespace MicroprojetoSprint
{
    public static class ConsoleHelper
    {
        public static void WriteColor(string text, ConsoleColor color)
        {
            var old = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ForegroundColor = old;
        }
    }
}
