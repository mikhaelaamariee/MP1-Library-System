using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MP1_LibSystem
{
    internal class Book
    {

        /// <summary>
        /// identifies the title of the book
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// identifies the author of the book
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// sets whether the book is borrowed or not
        /// checks if the book is borrowed
        /// </summary>
        public bool Borrowed { get; set; } = false;


        /// <summary>
        /// sets up a book with a title and author
        /// </summary>
        /// <param name="title"></param>
        /// <param name="author"></param>
        public Book(string title, string author)
        {
            Title = title;
            Author = author;
            
        }

    }
}
