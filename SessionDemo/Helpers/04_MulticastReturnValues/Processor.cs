using System;

namespace CSharpDelegatesEventsDemo.Helpers._04_MulticastReturnValues
{
    public delegate int ProcessDelegate(int value);

    public class Processor
    {
        public static int AddTen(int value)
        {
            Console.WriteLine($"  AddTen({value}) = {value + 10}");
            return value + 10;
        }

        public static int MultiplyByTwo(int value)
        {
            Console.WriteLine($"  MultiplyByTwo({value}) = {value * 2}");
            return value * 2;
        }

        public static int Square(int value)
        {
            Console.WriteLine($"  Square({value}) = {value * value}");
            return value * value;
        }
    }
}
