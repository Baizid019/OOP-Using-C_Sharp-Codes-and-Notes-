/* 

Title : Library management system with classes for library items, books, and magazines,
demonstrating inheritance and polymorphism. 

Requirements :

1. Create a base class called "LibraryItem" with the following:

   - Properties: "Title" (string), "ItemId" (int), "IsAvailable" (bool)

   - A constructor to initialize these properties

   - A virtual method "DisplayInfo()" that prints the item details

2. Create two derived classes:

   - "Book" class that inherits from "LibraryItem"

     - Additional property: "Author" (string)

     - Override the "DisplayInfo()" method to include author information


   - "Magazine" class that inherits from "LibraryItem"

     - Additional property: "IssueNumber" (int)

     - Override the "DisplayInfo()" method to include issue number

3. In the "Main" method:

   - Create 2 Book objects and 1 Magazine object

   - Display information for all items

   - Demonstrate borrowing an item (set "IsAvailable" to false)
 
*/

// Solution Code // 

using System;
namespace OOP_Project_1
{
    // Req 1 
    class LibraryItem
    {
        //Req 1(i)  
        public string Title { get; set; }
        public int ItemId { get; set; }
        public bool IsAvailable { get; set; }

        //Req 1(ii)  
        public LibraryItem(string title, int itemId, bool isAvailable)
        {
            Title = title;
            ItemId = itemId;
            IsAvailable = isAvailable;
        }

        //Req 1(iii)  
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Item ID: {ItemId}, Available: {IsAvailable}");
        }
    }

    // Req 2 

    // Req 2(i)
    class Book : LibraryItem
    {
        //Req 2(ii)
        public string Author { get; set; }
        public Book(string title, int itemId, bool isAvailable, string author) : base(title, itemId, isAvailable)
        {
            Author = author;
        }

        //Req 2(iii)
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Author : {Author}");
            Console.WriteLine();
        }
    }

    //Req 2(iv)
    class Magazine : LibraryItem
    {
        //Req 2(v)
        public int IssueNumber { get; set; }

        public Magazine(string title, int itemId, bool isAvailable, int issueNumber) : base(title, itemId, isAvailable)
        {
            IssueNumber = issueNumber;
        }

        // Req 2(vi)
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Issue Number : {IssueNumber}");
            Console.WriteLine();
        }

    }

    // Req 3 
    class Program
    {
        static void Main(string[] args)
        {
            // Req 3(i)
            Book book = new Book("Chottomone Nobijir (sa) Adorsho", 1, true, "Team Qaasas As-Salam");
            Book book2 = new Book("The C# Yellow Book", 2, true, "Rob Miles");
            Magazine magazine = new Magazine("National Geographic", 3, true, 202);

            book.DisplayInfo();
            book2.DisplayInfo();
            magazine.DisplayInfo();

            book.IsAvailable = false;

            book.DisplayInfo();

        }
    }
}