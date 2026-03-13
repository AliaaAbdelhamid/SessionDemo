using System;

namespace CSharpDelegatesEventsDemo.Helpers._08_LambdaClosures
{
    public class CounterFactory
    {
        public static Func<int> CreateCounter()
        {
            int count = 0;
            return () => ++count;
        }

        public static Func<int> CreateCounterWithStep(int step)
        {
            int count = 0;
            return () =>
            {
                count += step;
                return count;
            };
        }

        public static Action<int> CreateAccumulator(out Func<int> getTotal)
        {
            int total = 0;
            getTotal = () => total;
            return value => total += value;
        }
    }
}
