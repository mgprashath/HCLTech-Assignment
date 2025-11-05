namespace LibraryBookTrack
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Book> books = [
                new Book() { Title = "Clean Architecture", Author = "Robert C Martin" },
                new Book() { Title = "Cracking the Coading Interview", Author = "Gayle McDowell" },
                new Book() { Title = "Amazon Web Services in Action", Author="Michel & Andreas Witting"},
                new Book() { Title = "Clean Code", Author = "Robert C Martin" },
                new Book() { Title = "The Hundred-Page Machine Learning Book.", Author="Andriy Burkov"},
                new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien" },
                new Book { Title = "1984", Author = "George Orwell" },
                new Book { Title = "To Kill a Mockingbird", Author = "Harper Lee" },
                new Book { Title = "Pride and Prejudice", Author = "Jane Austen" }
                ];

            BookManager bookManager = new BookManager();

            Console.WriteLine("=== Library Book Tracker ===\n");

            while (true)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("1. Display All Books");
                Console.WriteLine("2. Search by Title");
                Console.WriteLine("3. Issue Book");
                Console.WriteLine("4. Return Book");
                Console.WriteLine("5. Display Available Books");
                Console.WriteLine("6. Exit");
                Console.Write("Enter choice (1–6): ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        bookManager.DisplayAllBooks(books);
                        break;

                    case "2":
                        bookManager.SearchBook(books);
                        break;

                    case "3":
                        bookManager.IssueBook(books);
                        break;

                    case "4":
                        bookManager.ReturnBook(books);
                        break;

                    case "5":
                        bookManager.DisplayAvailableBooks(books);
                        break;

                    case "6":
                        Console.WriteLine("Exiting Library Tracker... ");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }


    }
}