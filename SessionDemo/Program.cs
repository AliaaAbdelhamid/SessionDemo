using CSharpDelegatesEventsDemo.Helpers._01_DelegateBasics;
using CSharpDelegatesEventsDemo.Helpers._02_DelegatesAsParameters;
using CSharpDelegatesEventsDemo.Helpers._03_MulticastDelegates;
using CSharpDelegatesEventsDemo.Helpers._04_MulticastReturnValues;
using CSharpDelegatesEventsDemo.Helpers._08_LambdaClosures;
using CSharpDelegatesEventsDemo.Helpers._09_EventsBasics;
using CSharpDelegatesEventsDemo.Helpers._10_EventHandlerEventArgs;
using CSharpDelegatesEventsDemo.Helpers._11_DelegateVariance;

namespace CSharpDelegatesEventsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            #region 1. Delegate Basics
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("1. DELEGATE BASICS");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("A delegate is a type-safe function pointer.\n");

            Console.WriteLine("Declaration:");
            Console.WriteLine("  delegate int MathOperation(int a, int b);\n");

            MathOperation add = Calculator.Add;
            MathOperation subtract = Calculator.Subtract;
            MathOperation multiply = Calculator.Multiply;

            int a = 10, b = 5;
            Console.WriteLine($"a = {a}, b = {b}");
            Console.WriteLine($"add(a, b) = {add(a, b)}");
            Console.WriteLine($"subtract(a, b) = {subtract(a, b)}");
            Console.WriteLine($"multiply(a, b) = {multiply(a, b)}");

            Console.WriteLine("\nReassigning delegate:");
            MathOperation operation = Calculator.Add;
            Console.WriteLine($"operation(10, 5) = {operation(10, 5)}");
            operation = Calculator.Multiply;
            Console.WriteLine($"operation(10, 5) = {operation(10, 5)}");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 2. Delegates as Method Parameters
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("2. DELEGATES AS METHOD PARAMETERS");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            List<int> numbers = new() { 1, -2, 3, -4, 5, 12, 7, 15 };
            Console.WriteLine($"Numbers: [{string.Join(", ", numbers)}]\n");

            List<int> evens = NumberProcessor.Filter(numbers, NumberProcessor.IsEven);
            Console.WriteLine($"Filter(IsEven): [{string.Join(", ", evens)}]");

            List<int> positives = NumberProcessor.Filter(numbers, NumberProcessor.IsPositive);
            Console.WriteLine($"Filter(IsPositive): [{string.Join(", ", positives)}]");

            List<int> greaterThan10 = NumberProcessor.Filter(numbers, NumberProcessor.IsGreaterThanTen);
            Console.WriteLine($"Filter(IsGreaterThanTen): [{string.Join(", ", greaterThan10)}]");

            Console.WriteLine();

            List<int> doubled = NumberProcessor.Transform(numbers, NumberProcessor.Double);
            Console.WriteLine($"Transform(Double): [{string.Join(", ", doubled)}]");

            List<int> squared = NumberProcessor.Transform(numbers, NumberProcessor.Square);
            Console.WriteLine($"Transform(Square): [{string.Join(", ", squared)}]");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 3. Multicast Delegates
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("3. MULTICAST DELEGATES");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Multicast delegate can hold multiple methods.\n");

            NotifyDelegate notify = NotificationService.SendEmail;
            notify += NotificationService.SendSMS;
            notify += NotificationService.SendPush;

            Console.WriteLine("Invoking multicast delegate:");
            notify("Order confirmed!");

            Console.WriteLine("\nRemoving SMS from chain:");
            notify -= NotificationService.SendSMS;
            notify("Order shipped!");

            Console.WriteLine("\nAdding more handlers:");
            notify += NotificationService.LogToConsole;
            notify += NotificationService.SaveToFile;
            notify("Order delivered!");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 4. Multicast Delegates - Return Values
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("4. MULTICAST DELEGATES - RETURN VALUES");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Only the LAST method's return value is captured.\n");

            ProcessDelegate process = Processor.AddTen;
            process += Processor.MultiplyByTwo;
            process += Processor.Square;

            int input = 5;
            int result = process(input);
            Console.WriteLine($"\nInput: {input}");
            Console.WriteLine($"Final result (last method only): {result}");

            Console.WriteLine("\nTo get ALL return values, iterate manually:");
            Delegate[] delegates = process.GetInvocationList();
            Console.WriteLine($"\nInvocation list has {delegates.Length} methods:");
            foreach (ProcessDelegate del in delegates)
            {
                int res = del(input);
                Console.WriteLine($"  Result: {res}");
            }

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 5. Built-in Delegates - Action
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("5. BUILT-IN DELEGATES - ACTION (void return)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Action<T> = delegate that returns void\n");

            Console.WriteLine("Action                    → void Method()");
            Console.WriteLine("Action<T>                 → void Method(T arg)");
            Console.WriteLine("Action<T1, T2>            → void Method(T1 a, T2 b)");
            Console.WriteLine("Action<T1, T2, T3, ...>   → up to 16 parameters\n");

            Action greet = () => Console.WriteLine("  Hello!");
            greet();

            Action<string> greetPerson = name => Console.WriteLine($"  Hello, {name}!");
            greetPerson("Alice");

            Action<string, int> greetWithAge = (name, age) =>
                Console.WriteLine($"  Hello, {name}! You are {age} years old.");
            greetWithAge("Bob", 25);

            Console.WriteLine("\nUsing Action with List.ForEach:");
            List<int> nums = new() { 1, 2, 3, 4, 5 };
            Action<int> printSquare = n => Console.WriteLine($"  {n}² = {n * n}");
            nums.ForEach(printSquare);

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 6. Built-in Delegates - Func
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("6. BUILT-IN DELEGATES - FUNC (with return value)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Func<TResult> = delegate that returns TResult\n");

            Console.WriteLine("Func<TResult>              → TResult Method()");
            Console.WriteLine("Func<T, TResult>           → TResult Method(T arg)");
            Console.WriteLine("Func<T1, T2, TResult>      → TResult Method(T1 a, T2 b)");
            Console.WriteLine("Last type parameter is always return type\n");

            Func<int> getRandomNumber = () => new Random().Next(1, 100);
            Console.WriteLine($"getRandomNumber(): {getRandomNumber()}");

            Func<int, int> square = n => n * n;
            Console.WriteLine($"square(7): {square(7)}");

            Func<int, int, int> addFunc = (x, y) => x + y;
            Console.WriteLine($"add(10, 20): {addFunc(10, 20)}");

            Func<string, int, string> repeat = (s, n) => string.Concat(Enumerable.Repeat(s, n));
            Console.WriteLine($"repeat(\"Hi\", 3): {repeat("Hi", 3)}");

            Func<int, bool> isEven = n => n % 2 == 0;
            Console.WriteLine($"isEven(4): {isEven(4)}, isEven(5): {isEven(5)}");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 7. Built-in Delegates - Predicate
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("7. BUILT-IN DELEGATES - PREDICATE (bool return)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Predicate<T> = Func<T, bool> (returns bool)\n");

            Predicate<int> isPositive = n => n > 0;
            Predicate<string> isLong = s => s.Length > 5;

            Console.WriteLine($"isPositive(5): {isPositive(5)}");
            Console.WriteLine($"isPositive(-3): {isPositive(-3)}");
            Console.WriteLine($"isLong(\"Hello\"): {isLong("Hello")}");
            Console.WriteLine($"isLong(\"HelloWorld\"): {isLong("HelloWorld")}");

            Console.WriteLine("\nUsing Predicate with List methods:");
            List<int> list = new() { -5, 3, -2, 8, -1, 9, 4 };
            Console.WriteLine($"List: [{string.Join(", ", list)}]");

            Predicate<int> isNegative = n => n < 0;
            List<int> negatives = list.FindAll(isNegative);
            Console.WriteLine($"FindAll(isNegative): [{string.Join(", ", negatives)}]");

            bool anyNegative = list.Exists(isNegative);
            Console.WriteLine($"Exists(isNegative): {anyNegative}");

            int firstNegative = list.Find(isNegative);
            Console.WriteLine($"Find(isNegative): {firstNegative}");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 8. Anonymous Methods
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("8. ANONYMOUS METHODS (C# 2.0)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Anonymous method = inline method without name\n");

            Console.WriteLine("Syntax: delegate(parameters) { body };\n");

            Func<int, int, int> multiply2 = delegate (int x, int y)
            {
                return x * y;
            };
            Console.WriteLine($"multiply(6, 7) = {multiply2(6, 7)}");

            Action<string> printUpper = delegate (string s)
            {
                Console.WriteLine($"  {s.ToUpper()}");
            };
            printUpper("hello world");

            Predicate<int> greaterThan5 = delegate (int n)
            {
                return n > 5;
            };
            Console.WriteLine($"greaterThan5(10): {greaterThan5(10)}");
            Console.WriteLine($"greaterThan5(3): {greaterThan5(3)}");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 9. Lambda Expressions
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("9. LAMBDA EXPRESSIONS (C# 3.0)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Lambda = shorter syntax for anonymous methods\n");

            Console.WriteLine("Syntax variations:");
            Console.WriteLine("  (parameters) => expression");
            Console.WriteLine("  (parameters) => { statements }");
            Console.WriteLine("  parameter => expression  (single param, no parentheses)\n");

            Func<int, int> squareLambda = x => x * x;
            Console.WriteLine($"x => x * x: square(5) = {squareLambda(5)}");

            Func<int, int, int> addLambda = (x, y) => x + y;
            Console.WriteLine($"(x, y) => x + y: add(3, 4) = {addLambda(3, 4)}");

            Func<int, int, int> maxLambda = (x, y) =>
            {
                if (x > y) return x;
                else return y;
            };
            Console.WriteLine($"max(10, 20) = {maxLambda(10, 20)}");

            Action<string> printLambda = msg => Console.WriteLine($"  Message: {msg}");
            printLambda("Hello from Lambda!");

            Predicate<string> isEmpty = s => string.IsNullOrEmpty(s);
            Console.WriteLine($"isEmpty(\"\"): {isEmpty("")}");
            Console.WriteLine($"isEmpty(\"text\"): {isEmpty("text")}");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 10. Lambda Closures
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("10. LAMBDA CLOSURES (Capturing Variables)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Lambda can capture variables from outer scope.\n");

            int multiplier = 3;
            Func<int, int> multiplyBy = n => n * multiplier;
            Console.WriteLine($"multiplier = {multiplier}");
            Console.WriteLine($"multiplyBy(5) = {multiplyBy(5)}");

            multiplier = 10;
            Console.WriteLine($"multiplier = {multiplier}");
            Console.WriteLine($"multiplyBy(5) = {multiplyBy(5)} (uses current value!)");

            Console.WriteLine("\nCounter example (closure maintains state):");
            Func<int> counter = CounterFactory.CreateCounter();
            Console.WriteLine($"counter() = {counter()}");
            Console.WriteLine($"counter() = {counter()}");
            Console.WriteLine($"counter() = {counter()}");

            Console.WriteLine("\nTwo independent counters:");
            Func<int> counter1 = CounterFactory.CreateCounter();
            Func<int> counter2 = CounterFactory.CreateCounter();
            Console.WriteLine($"counter1: {counter1()}, {counter1()}, {counter1()}");
            Console.WriteLine($"counter2: {counter2()}, {counter2()}");

            Console.WriteLine("\nAccumulator example:");
            CounterFactory.CreateAccumulator(out Func<int> getTotal);
            Action<int> accumulate = CounterFactory.CreateAccumulator(out getTotal);
            accumulate(10);
            accumulate(20);
            accumulate(30);
            Console.WriteLine($"Total: {getTotal()}");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 11. Events (Delegate-Based)
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("11. EVENTS (Delegate-Based)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Event = special delegate with restricted access\n");

            Console.WriteLine("Publisher: defines and raises the event");
            Console.WriteLine("Subscriber: handles the event\n");

            Button button = new("Submit");

            button.OnClick += () => Console.WriteLine("  Handler 1: Validating form...");
            button.OnClick += () => Console.WriteLine("  Handler 2: Saving data...");
            button.OnClick += () => Console.WriteLine("  Handler 3: Showing confirmation...");

            Console.WriteLine("Clicking button:");
            button.Click();

            Console.WriteLine("\nDifference between delegate and event:");
            Console.WriteLine("  • delegate: Can be invoked from outside the class");
            Console.WriteLine("  • event: Can only be invoked from within the class");
            Console.WriteLine("  • event: Can only use += and -= from outside");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 12. EventHandler and EventArgs
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("12. EVENTHANDLER AND EVENTARGS");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Standard .NET event pattern:");
            Console.WriteLine("  event EventHandler<TEventArgs> EventName;\n");

            Stock apple = new("AAPL", 150.00m);

            apple.PriceChanged += (sender, e) =>
            {
                Console.WriteLine($"  [{e.Symbol}] Price changed: {e.OldPrice:C} → {e.NewPrice:C}");
                Console.WriteLine($"  Change: {e.Change:+0.00;-0.00} ({e.ChangePercent:+0.00;-0.00}%)");
            };

            apple.PriceChanged += (sender, e) =>
            {
                if (e.ChangePercent > 5)
                    Console.WriteLine($"  ⚠️ ALERT: Significant price increase!");
                else if (e.ChangePercent < -5)
                    Console.WriteLine($"  ⚠️ ALERT: Significant price drop!");
            };

            Console.WriteLine("Changing stock price:");
            apple.Price = 155.00m;
            Console.WriteLine();
            apple.Price = 140.00m;
            Console.WriteLine();
            apple.Price = 142.00m;

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 13. Delegate Covariance
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("13. DELEGATE COVARIANCE (Return Types)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Covariance: Return type can be more derived than declared.\n");

            Func<Animal> animalFactory = AnimalFactory.CreateDog;
            Animal animal = animalFactory();
            Console.WriteLine($"animalFactory() returned: {animal}");

            animalFactory = AnimalFactory.CreateCat;
            animal = animalFactory();
            Console.WriteLine($"animalFactory() returned: {animal}");

            Console.WriteLine("\nExplanation:");
            Console.WriteLine("  Func<Animal> can hold Func<Dog> or Func<Cat>");
            Console.WriteLine("  Because Dog and Cat ARE Animals (return more derived)");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion

            #region 14. Delegate Contravariance
            Console.WriteLine("══════════════════════════════════════════════════════════════════");
            Console.WriteLine("14. DELEGATE CONTRAVARIANCE (Parameter Types)");
            Console.WriteLine("══════════════════════════════════════════════════════════════════\n");

            Console.WriteLine("Contravariance: Parameter can be less derived than declared.\n");

            Action<Animal> handleAnimal = AnimalHandler.HandleAnimal;
            Action<Dog> handleDog = handleAnimal;

            Console.WriteLine("Calling handleDog with a Dog:");
            handleDog(new Dog("Max", "German Shepherd"));

            Console.WriteLine("\nExplanation:");
            Console.WriteLine("  Action<Dog> can hold Action<Animal>");
            Console.WriteLine("  Because a method that handles any Animal can handle a Dog");

            Console.WriteLine("\n" + new string('─', 70) + "\n");
            #endregion
        }
    }
}
