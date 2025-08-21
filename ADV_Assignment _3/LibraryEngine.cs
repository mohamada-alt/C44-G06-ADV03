using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_Assignment__3
{
    public delegate string BookDelegate(Book b);

    public class LibraryEngine
    {
        // Version 1: Using User Defined Delegate
        public static void ProcessBooks(List<Book> BList, BookDelegate fPtr)
        {
            foreach (Book B in BList)
            {
                Console.WriteLine(fPtr(B));
            }
        }

        // Version 2: Using Built-in Func<T, TResult>
        public static void ProcessBooks(List<Book> BList, Func<Book, string> fPtr)
        {
            foreach (Book B in BList)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }
}
