using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MP1_LibSystem
{
    internal class Library
    {
        public List<Book> Books = new List<Book>();
        public List<Borrower> Borrowers = new List<Borrower>();

        /// <summary>
        /// adds a book to the library system
        /// </summary>
        /// <param name="book"></param>
        public void AddBook (Book book)
        {
            Books.Add(book);
        }

        /// <summary>
        /// adds a borrower to the library system
        /// </summary>
        /// <param name="borrower"></param>
        public void RegisterBorrower (Borrower borrower)
        {
            Borrowers.Add(borrower);
        }

        /// <summary>
        /// adds a borrowed book to the borrower
        /// </summary>
        /// <param name="RegisterBorrower"></param>
        /// <param name="BookTitle"></param>
        public void BookIsBorrowed (string RegisterBorrower, string BookTitle)
        {
            Borrower Br = FindBorrower(RegisterBorrower);
            Book Bk = FindBook(BookTitle);

            if (Br == null)
            {
                Console.WriteLine("Borrower not found.");
                return;
            }

            if (Bk == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            if (Br.BorrowedBook != null)
            {
                Console.WriteLine($"{Br.Name} has already borrowed a book.");
                return;
            }

            if (Bk.Borrowed)
            {
                Console.WriteLine($"{Bk.Title} is already borrowed.");
                return;
            }

            Br.BorrowedBook = Bk;
            Bk.Borrowed = true;

            Console.WriteLine($"{Br.Name} has borrowed {Bk.Title}.");

        }

        /// <summary>
        /// searches for a borrower by name
        /// </summary>
        /// <param name="borrowerName"></param>
        /// <returns></returns>
        private Borrower FindBorrower(string borrowerName)
        {
            foreach (var borrower in Borrowers)
            {
                if (borrower.Name.Equals(borrowerName, StringComparison.OrdinalIgnoreCase))
                {
                    return borrower;
                }
            }
            return null;
        }

        /// <summary>
        /// finds a book by title
        /// </summary>
        /// <param name="bookTitle"></param>
        /// <returns></returns>
        private Book FindBook(string bookTitle)
        {
            foreach (var book in Books)
            {
                if (book.Title.Equals(bookTitle, StringComparison.OrdinalIgnoreCase))
                {
                    return book;
                }
            }
            return null;
        }
    }
}
