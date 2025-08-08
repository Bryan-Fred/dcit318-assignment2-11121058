using System;

namespace Assignment2
{
    class Program
    {
        static void Main(string[] args)
        {
            // === TASK 1: Inheritance and Method Overriding ===
            Console.WriteLine("=== TASK 1: Inheritance and Method Overriding ===");
            Animal genericAnimal = new Animal();
            Animal dog = new Dog();
            Animal cat = new Cat();

            genericAnimal.MakeSound();
            dog.MakeSound();
            cat.MakeSound();

            Console.WriteLine();

            // === TASK 2: Abstract Classes and Methods ===
            Console.WriteLine("=== TASK 2: Abstract Classes and Methods ===");
            Shape circle = new Circle(5);
            Shape rectangle = new Rectangle(4, 6);

            Console.WriteLine($"Circle area: {circle.GetArea():F2}");
            Console.WriteLine($"Rectangle area: {rectangle.GetArea():F2}");

            Console.WriteLine();

            // === TASK 3: Interfaces ===
            Console.WriteLine("=== TASK 3: Interfaces ===");
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();

            car.Move();
            bicycle.Move();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
