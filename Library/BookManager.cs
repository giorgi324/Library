using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp
{
    public class BookManager
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine("Book successfully added!");
        }

        public void RemoveBook(string title)
        {
            var book = books.FirstOrDefault(b => b.Title.ToLower() == title.ToLower());
            if (book != null)
            {
                books.Remove(book);
                Console.WriteLine("Book removed.");
            }
            else
            {
                Console.WriteLine("No book found with that title.");
            }
        }

        public void ShowAllBooks()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("The library is empty.");
                return;
            }

            Console.WriteLine("\n Books in the library:");
            foreach (var book in books)
                Console.WriteLine(book);
        }
    }
}
