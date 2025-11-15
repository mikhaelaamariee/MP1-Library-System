using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MP1_LibSystem
{
    internal class Borrower
    {

        /// <summary>
        /// gets or sets the name of the borrower
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// gets or sets the book borrowed by the borrower
        /// </summary>
        public Book BorrowedBook { get; set; } = null;

        /// <summary>
        /// constructs a borrower with a name
        /// </summary>
        /// <param name="name"></param>
        public Borrower (string name)
        {
            Name = name;
        }
    }
}
