using System;

namespace CSharpDelegatesEventsDemo.Helpers._11_DelegateVariance
{
    public class Animal
    {
        public string Name { get; set; }
        public Animal(string name) { Name = name; }
        public override string ToString() => $"Animal: {Name}";
    }

    public class Dog : Animal
    {
        public string Breed { get; set; }
        public Dog(string name, string breed) : base(name) { Breed = breed; }
        public override string ToString() => $"Dog: {Name} ({Breed})";
    }

    public class Cat : Animal
    {
        public Cat(string name) : base(name) { }
        public override string ToString() => $"Cat: {Name}";
    }

    public class AnimalFactory
    {
        public static Animal CreateAnimal() => new Animal("Generic Animal");
        public static Dog CreateDog() => new Dog("Buddy", "Labrador");
        public static Cat CreateCat() => new Cat("Whiskers");
    }

    public class AnimalHandler
    {
        public static void HandleAnimal(Animal animal)
        {
            Console.WriteLine($"  Handling: {animal}");
        }

        public static void HandleDog(Dog dog)
        {
            Console.WriteLine($"  Handling Dog: {dog}");
        }
    }
}
