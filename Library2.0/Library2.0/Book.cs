using System;
using System.Collections.Generic;
using System.Text;

namespace Library2._0
{
    internal class Book
    {
        public string Title { get; set; }
        public int PagesRead { get; set; }

        public Book(string bookTitle) //Con
        {
            Title = bookTitle;
            
        }

        public void Read(int pages)
        {
            PagesRead = 50;
            PagesRead += pages; //50 += 20 = 70
        }
    }
}
