using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public class DVD : LibraryItem
    {
        public int RunTime { get; set; } // in minutes
        public String Director { get; set; }
        public DVD(String title, String author, DateTime publication_date, int runTime) : base(title, author, publication_date)
        {
            RunTime = runTime;
        }
        public override void CheckOut()
        {
            if (Available)
            {
                Available = false;
                Console.WriteLine($"You have checked out '{Title}' directed by {Director}.");
            }
            else
            {
                Console.WriteLine($"Sorry, '{Title}' is currently not available.");
            }
        }
        public override void ReturnItem()
        {
            if (!Available)
            {
                Available = true;
                Console.WriteLine($"You have returned '{Title}'. Thank you!");
            }
            else
            {
                Console.WriteLine($"'{Title}' was not checked out.");
            }
        }
    }
    
}
