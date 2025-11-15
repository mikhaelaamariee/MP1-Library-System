using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MP1_LibSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            //add books to library

            //harry potter books
            library.AddBook(new Book("Harry Potter and the Philosopher's Stone", "J.K. Rowling"));
            library.AddBook(new Book("Harry Potter and the Chamber of Secrets", "J.K. Rowling"));
            library.AddBook(new Book("Harry Potter and the Prisoner of Azkaban", "J.K. Rowling"));
            library.AddBook(new Book("Harry Potter and the Goblet of Fire", "J.K. Rowling"));
            library.AddBook(new Book("Harry Potter and the Order of the Phoenix", "J.K. Rowling"));
            library.AddBook(new Book("Harry Potter and the Half-Blood Prince", "J.K. Rowling"));
            library.AddBook(new Book("Harry Potter and the Deathly Hallows", "J.K. Rowling"));

            //bridgerton books
            library.AddBook(new Book("The Duke and I", "Julia Quinn"));
            library.AddBook(new Book("The Viscount Who Loved Me", "Julia Quinn"));
            library.AddBook(new Book("An Offer from a Gentleman", "Julia Quinn"));
            library.AddBook(new Book("Romancing Mister Bridgerton", "Julia Quinn"));
            library.AddBook(new Book("To Sir Philip, With Love", "Julia Quinn"));
            library.AddBook(new Book("When He Was Wicked", "Julia Quinn"));
            library.AddBook(new Book("It's In His Kiss", "Julia Quinn"));
            library.AddBook(new Book("On the Way to the Wedding", "Julia Quinn"));

            //other books that i like
            library.AddBook(new Book("Wuthering Heights", "Emily Bronte"));
            library.AddBook(new Book("Phantom of the Opera", "Gaston Leroux"));
            library.AddBook(new Book("The Fountain", "Darren Aronofsky"));
            library.AddBook(new Book("Romeo and Juliet", "William Shakespeare"));
            library.AddBook(new Book("The Corpse Bride", "Freidrich August"));


            //register borrowers

            //bts members
            library.RegisterBorrower(new Borrower("Seokjin"));
            library.RegisterBorrower(new Borrower("Namjoon"));
            library.RegisterBorrower(new Borrower("Yoongi"));
            library.RegisterBorrower(new Borrower("Hoseok"));
            library.RegisterBorrower(new Borrower("Taehyung"));
            library.RegisterBorrower(new Borrower("Jimin"));
            library.RegisterBorrower(new Borrower("Jungkook"));

            //enhypen members
            library.RegisterBorrower(new Borrower("Jungwon"));
            library.RegisterBorrower(new Borrower("Heeseung"));
            library.RegisterBorrower(new Borrower("Jay"));
            library.RegisterBorrower(new Borrower("Jake"));
            library.RegisterBorrower(new Borrower("Sunghoon"));
            library.RegisterBorrower(new Borrower("Sunoo"));
            library.RegisterBorrower(new Borrower("Riki"));

            //borrow books
            library.BookIsBorrowed($"Jungkook", "Harry Potter and the Deathly Hallows");
            library.BookIsBorrowed("Jimin", "The Duke and I");
            library.BookIsBorrowed("Heeseung", "Wuthering Heights");
            library.BookIsBorrowed("Seokjin", "Phantom of the Opera");
            library.BookIsBorrowed("Namjoon", "The Fountain");
            library.BookIsBorrowed("Yoongi", "Romeo and Juliet");

            //tries to borrow a book that is already borrowed
            library.BookIsBorrowed("Taehyung", "The Fountain");
            library.BookIsBorrowed("Hoseok", "Phantom of the Opera");

            //tries to borrow a book with unregistered borrower
            library.BookIsBorrowed("Hanbin", "Harry Potter and the Goblet of Fire");


        }
    }
}
