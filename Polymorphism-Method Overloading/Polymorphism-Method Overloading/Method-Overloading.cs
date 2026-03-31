/* 

Polymorphism -
Method Overloading /  Compiletime Polymorphism / Static polymorphism.
This process is called static binding or early binding because it happens before the program runs.

*/

/*
 
Create a class named Test with two properties: s (string) and num (int).
overload a method named DisplayInfo in the Test class to display different information 
based on the parameters passed.

*/
 
using System;

namespace Bismillah
{
    public class Test   
    {
        public string s { get; set; }
        public int num { get; set; }

        // Method Overloading //
        public void DisplayInfo()
        {
            Console.WriteLine("No data provided");
        }

        public void DisplayInfo(string s)
        {
            this.s = s;
            Console.WriteLine($"Name: {s}");
        }

        public void DisplayInfo(string s, int num)
        {
            this.s = s;
            this.num = num;
            Console.WriteLine($"Name: {s}, Number: {num}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Test fol = new Test();

            fol.DisplayInfo();
            fol.DisplayInfo("Baizid");
            fol.DisplayInfo("Zaman", 19);
        }
    }
}
