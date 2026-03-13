namespace CSharpDelegatesEventsDemo.Helpers._01_DelegateBasics
{
    public delegate int MathOperation(int a, int b);

    public class Calculator
    {
        public static int Add(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;
        public static int Multiply(int a, int b) => a * b;
        public static int Divide(int a, int b) => b != 0 ? a / b : 0;
    }
}
