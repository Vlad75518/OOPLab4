using System;

namespace OOPLab4
{
    // === 1. Делегат для підрахунку заголовних символів ===
    public delegate int UppercaseCountDelegate(string input);

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // --------------------- Частина 1 -------------------------
            Console.WriteLine("=== Частина 1. Делегати та лямбда-вирази ===");

            string test = "Hello WORLD! CSharp OOP";

            // Анонімний метод
            UppercaseCountDelegate anon = delegate (string str)
            {
                int count = 0;
                foreach (char c in str)
                    if (char.IsUpper(c)) count++;
                return count;
            };

            // Лямбда-вираз
            UppercaseCountDelegate lambda = (str) =>
            {
                int count = 0;
                foreach (char c in str)
                    if (char.IsUpper(c)) count++;
                return count;
            };

            Console.WriteLine($"Анонімний метод: {anon(test)} великих літер");
            Console.WriteLine($"Лямбда-вираз: {lambda(test)} великих літер");


            // --------------------- Частина 2–3. Події -------------------------
            Console.WriteLine("\n=== Частина 2–3. Події ===");

            MathOperations math = new MathOperations();
            MathEventHandler handler = new MathEventHandler();

            // Підписка на подію
            math.ResultIsZero += handler.OnResultIsZero;

            // Виклик операцій
            math.Add(5, -5);        // генерує подію
            math.Multiply(3, 0);    // генерує подію
            math.Subtract(10, 3);   // НЕ генерує

            Console.ReadLine();
        }
    }
}
