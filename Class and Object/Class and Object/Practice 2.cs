/*

i)  Create a class called Book with three properties:
    title, author, and price.

ii) Create a method showDetails() to display the book's title,
    author, and price.

iii) In the Main method, create an object of the Book class,
     assign values to title, author, and price,
     and call the showDetails() method to display the information.

*/


using System;

namespace bismillah
{
    class Book
    {
        public string title;
        public string author;
        public int price;

        public void showdetails()
        {
            Console.WriteLine($"Title : {title} , Author : {author} , Price : {price} ");
        }
    }

    class program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            book.title = "Chottomone Nobjir (sa)  Adorsho";
            book.author = "Baizid Kamruzzaman";
            book.price = 200;

            book.showdetails();
        }
    }
}
