/* 
Create a C# class called Book that represents a book in a library. The class should have:

1. Properties:

   - Title (string): The title of the book

   - Author (string): The author of the book

   - Pages (int): The number of pages in the book

   - IsAvailable (bool): Whether the book is available for borrowing

2. Constructor:

   - A constructor that initializes Title, Author, and Pages, and sets IsAvailable to true

3. Methods:

   - BorrowBook(): Sets IsAvailable to false and prints "Book has been borrowed"

   - ReturnBook(): Sets IsAvailable to true and prints "Book has been returned"

   - DisplayInfo(): Prints the book's title, author, number of pages, and availability status

*/

using System; 
namespace oop_task; 

class Book
{
    // Req 1 
    public string Title { get; set; }
    public string Author { get; set; }   
    public int Pages { get; set; }   
    public bool IsAvailable { get; set; }

    // Req 2 
    public Book ( string title , string  author , int pages)
    {
        Title = title;
        Author = author;    
        Pages = pages; 
        IsAvailable = true; 
    }
    // Req 3(i) 
    public void BorrowBook()
    {
        if (IsAvailable)
        {
            IsAvailable = false;
            Console.WriteLine("Book has been borrowed");
        }
        else
        {
            Console.WriteLine($"Sorry, '{Title}' is currently not available.");
        }
    }
    // Req 3(ii)
    public void ReturnBook()
    {
        if (!IsAvailable)
        {
            IsAvailable = true;
            Console.WriteLine("Book has been returned");
        }
        else
        {
            Console.WriteLine($"'{Title}' was not borrowed.");
        }
    }
    // Req 3(iii)
    public void DisplayInfo()
    {
        Console.WriteLine($"Title: {Title}, Author: {Author},Pages: {Pages} ,Available: {(IsAvailable ? "True" : "False")}");
    }

}

class Program 
{ 
    static void Main(string[] args) 
    {
        Book book = new Book("Charidike Shotru", "Qazi Anwar Hussain", 327);

        book.DisplayInfo();

        book.BorrowBook();

        book.DisplayInfo();

        book.ReturnBook();

        book.DisplayInfo();
    }
}
