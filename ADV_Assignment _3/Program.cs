
using System;
using System.Collections.Generic;
using ADV_Assignment__3;
namespace ADV_Assignment__3
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("123", "C# Programming", new string[] {"John", "Alice"}, new DateTime(2022, 1, 1), 300),
                new Book("456", "OOP Concepts", new string[] {"Mark"}, new DateTime(2021, 5, 10), 150),
                new Book("789", "Design Patterns", new string[] {"Robert", "Martin"}, new DateTime(2020, 11, 20), 500)
            };

            Console.WriteLine("=== Using User Defined Delegate ===");
            LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetTitle));
            LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetAuthors));
            LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetPrice));

            Console.WriteLine("\n=== Using Built-in Func Delegate ===");
            LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetTitle));
            LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetAuthors));
            LibraryEngine.ProcessBooks(books, new BookDelegate(BookFunctions.GetPrice));

            Console.ReadLine();
        }
    }
}