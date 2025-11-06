using OOPLab4;
using System;

namespace OOPLab4
{
    public class MathEventHandler
    {
        public void OnResultIsZero(object sender, MathOperationEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n >>> Подія: результат дорівнює нулю!");
            Console.ResetColor();

            Console.WriteLine($"Операція: {e.Operation}");
            Console.WriteLine($"Операнди: {e.A}, {e.B}");
            Console.WriteLine($"Результат: {e.Result}");
        }
    }
}
