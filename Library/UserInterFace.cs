using System;

namespace LibraryApp
{
    public class UserInterface
    {
        private BookManager bookManager = new BookManager();

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("\n=== Library Menu ===");
                Console.WriteLine("1. Add a book");
                Console.WriteLine("2. Remove a book");
                Console.WriteLine("3. View all books");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBookUI();
                        break;
                    case "2":
                        RemoveBookUI();
                        break;
                    case "3":
                        bookManager.ShowAllBooks();
                        break;
                    case "4":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        private void AddBookUI()
        {
            Console.Write("Enter title: ");
            string title = Console.ReadLine();

            Console.Write("Enter author: ");
            string author = Console.ReadLine();

            Console.Write("Enter publication year: ");
            if (int.TryParse(Console.ReadLine(), out int year))
            {
                if (Validation.IsValidYear(year))
                {
                    bookManager.AddBook(new Book(title, author, year));
                }
                else
                {
                    Console.WriteLine("⚠ Invalid year!");
                }
            }
            else
            {
                Console.WriteLine(" Please enter a valid number!");
            }
        }

        private void RemoveBookUI()
        {
            Console.Write("Enter the title of the book to remove: ");
            string title = Console.ReadLine();
            bookManager.RemoveBook(title);
        }
    }
}
