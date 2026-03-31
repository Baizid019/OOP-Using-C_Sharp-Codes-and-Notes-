/* 
 
 i)  Create a Class Student with two properties name and age.
     Create a method showinfo() to display the name and age of the student.
 ii) In the Main method, create an object of the Student class, set the name and age,
     and call the showinfo() method to display the information. 

*/

using System;

namespace Bismillah
{
    class Student
    {
        public string name;
        public int age;

        public void showinfo()
        {
            Console.WriteLine($"Name : {name} , Age : {age}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();

            student.name = "Baizid Kamruzzaman";
            student.age = 26;

            student.showinfo();
        }

    }
}

