using System;

namespace Assignment2
{
    class Program
    {
        static void Main(string[] args)
        {
            // === TASK 1 ===
            // Animal genericAnimal = new Animal();
            // Animal dog = new Dog();
            // Animal cat = new Cat();

            // genericAnimal.MakeSound();
            // dog.MakeSound();
            // cat.MakeSound();

            // === TASK 2 ===
            Shape circle = new Circle(5);
            Shape rectangle = new Rectangle(4, 6);

            Console.WriteLine($"Circle area: {circle.GetArea():F2}");
            Console.WriteLine($"Rectangle area: {rectangle.GetArea():F2}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
