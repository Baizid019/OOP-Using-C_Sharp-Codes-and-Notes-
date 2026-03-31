
using System;
namespace Bismillah
{

    class Program
    {
        class Student
        {
            public string name;
            public int age;

            public Student(string name, int age)
            {
                this.name = name;
                this.age = age;
                // Console.WriteLine("ok"); 
            }
            public void showinfo()
            {
                Console.WriteLine("Name : {0} , Age : {1} ", name, age);
            }
        }
        static void Main(string[] args)
        {
            Student student = new Student("Baizid", 26);

            student.showinfo();

        }
    }
}
