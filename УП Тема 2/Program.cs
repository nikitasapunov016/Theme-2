using System;

namespace tema2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine();

            string name = "Никита";
            Приветствие(name);

            int результат = w(3, 4);
            Console.WriteLine($"Результат: {результат}");
        }

        public static void Приветствие(string name)
        {
            Console.WriteLine($"Привет, {name} хорошо сделано!");
        }

        private static int w (int a, int b)
        {
            return a * b;
        }
    }
}
