using OOPLab4;
using System;

namespace OOPLab4
{
    public class MathOperations
    {
        // Подія
        public event EventHandler<MathOperationEventArgs> ResultIsZero;

        protected virtual void OnResultIsZero(MathOperationEventArgs e)
        {
            ResultIsZero?.Invoke(this, e);
        }

        public int Add(int a, int b)
        {
            int result = a + b;
            Console.WriteLine($"Add: {a} + {b} = {result}");
            if (result == 0)
                OnResultIsZero(new MathOperationEventArgs("Add", a, b, result));
            return result;
        }

        public int Subtract(int a, int b)
        {
            int result = a - b;
            Console.WriteLine($"Subtract: {a} - {b} = {result}");
            if (result == 0)
                OnResultIsZero(new MathOperationEventArgs("Subtract", a, b, result));
            return result;
        }

        public int Multiply(int a, int b)
        {
            int result = a * b;
            Console.WriteLine($"Multiply: {a} * {b} = {result}");
            if (result == 0)
                OnResultIsZero(new MathOperationEventArgs("Multiply", a, b, result));
            return result;
        }
    }
}
