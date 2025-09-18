using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public abstract class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime Publication_date { get; set; }
        public Boolean Available { get; set; }
        public abstract void CheckOut();
        public abstract void ReturnItem();
        public LibraryItem(string title, string author, DateTime publication_date)
        {
            Title = title;
            Author = author;
            Publication_date = publication_date;
            Available = true;
        }
    }
}
