using System;

namespace Bismillah
{
    public class Student
    {
        private string name;
        private int id;

        // Property for name
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // Setter for id
        public void SetId(int id)
        {
            this.id = id;
        }

        // Getter for id
        public int GetId()
        {
            return id;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Name: {name}, ID: {id}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();

            // Correct usage of property
            s1.Name = "Amin";   // set
            s1.SetId(106);

            Console.WriteLine("Name: " + s1.Name); // get
            Console.WriteLine("ID: " + s1.GetId());

            s1.ShowInfo();
        }
    }
}