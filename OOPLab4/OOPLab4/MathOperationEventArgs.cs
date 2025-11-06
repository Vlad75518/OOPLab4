using System;

namespace OOPLab4
{
    public class MathOperationEventArgs : EventArgs
    {
        public string Operation { get; }
        public int A { get; }
        public int B { get; }
        public int Result { get; }

        public MathOperationEventArgs(string operation, int a, int b, int result)
        {
            Operation = operation;
            A = a;
            B = b;
            Result = result;
        }
    }
}
