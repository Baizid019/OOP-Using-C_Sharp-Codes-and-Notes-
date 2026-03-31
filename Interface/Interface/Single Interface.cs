// Single Interface

interface IAnimal
{
    void animalSound(); // interface method (does not have a body)
}

// Cat "implements" the IAnimal interface
class Cat : IAnimal
{
    public void animalSound()
    {
        // The body of animalSound() is provided here
        Console.WriteLine("The cat says: meow meow");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Cat myCat = new Cat();  // Create a Cat object
        myCat.animalSound();
    }
}
