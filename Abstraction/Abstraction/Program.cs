using System;

// Abstract class //
abstract class Animal
{
    // Abstract method (does not have a body)
    public abstract void animalSound();

    // Regular method
    public void sleep()
    {
        Console.WriteLine("Zzz");
    }
}

// Derived class (inherit from Animal)
class Dog : Animal
{
    public override void animalSound()
    {
        // The body of animalSound() is provided here
        Console.WriteLine("The dog says: bark bark");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Dog myDog = new Dog(); // Create a Dog object
        myDog.animalSound();   // Call the abstract method
        myDog.sleep();         // Call the regular method
    }
}