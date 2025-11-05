using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryBookTrack
{
    public class BookManager
    {
        public void DisplayAllBooks(List<Book> books)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("All Books:\n");
            foreach (var book in books)
                Console.WriteLine($"* {book}\n");
            Console.ResetColor();
        }

        public void SearchBook(List<Book> books)
        {
            Console.Write("Enter title to search: ");
            string title = Console.ReadLine().Trim().ToLower();

            var found = books.Find(b => b.Title.ToLower().Contains(title));

            if (found != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Found: {found}\n");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Book not found.\n");
            }

            Console.ResetColor ();
        }

        public void IssueBook(List<Book> books)
        {
            Console.Write("Enter title to issue: ");
            string title = Console.ReadLine().Trim().ToLower();

            var book = books.Find(b => b.Title.ToLower() == title);

            if (book == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Book not found.\n");
            }
            else if (book.IsIssued)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Book is already issued.\n");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                book.IsIssued = true;
                Console.WriteLine($"'{book.Title}' has been issued.\n");
            }

            Console.ResetColor();
        }

        public void ReturnBook(List<Book> books)
        {
            Console.Write("Enter title to return: ");
            string title = Console.ReadLine().Trim().ToLower();

            var book = books.Find(b => b.Title.ToLower() == title);

            if (book == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Book not found.\n");
            }
            else if (!book.IsIssued)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Book was not issued.\n");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                book.IsIssued = false;
                Console.WriteLine($"'{book.Title}' has been returned.\n");
            }

            Console.ResetColor();
        }

        public void DisplayAvailableBooks(List<Book> books)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Available Books:\n");
            foreach (var book in books)
            {
                if (!book.IsIssued)
                    Console.WriteLine($"{book}\n");
            }
            Console.ResetColor();
        }
    }
}
