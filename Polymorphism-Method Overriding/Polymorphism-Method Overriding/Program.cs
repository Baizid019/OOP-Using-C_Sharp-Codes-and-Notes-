using System;

namespace Bismillah
{
    public class Parent
    {
        public virtual void Sound()
        {
            Console.WriteLine("Woof Woof");
        }
    }

    public class Child1 : Parent
    {
        public override void Sound()
        {
            Console.WriteLine("Hamba Hamba");
        }
    }

    public class Child2 : Parent
    {
        public override void Sound()
        {
            Console.WriteLine("Meow Meow");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Parent c = new Child2();
            c.Sound();
        }
    }
}

