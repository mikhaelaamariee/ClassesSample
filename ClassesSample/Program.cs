using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassesSample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Books book1 = new Books("The Great Gatsby", "F. Scott Fitzgerald", "f");
            Books book2 = new Books(623521, "A Brief History of Time", "Stephen Hawking", "N");
            Books book3 = new Books("The Art of War", "Sun Tzu", "n");
            Books book4 = new Books(982341, "1984", "George Orwell", "F");
            
            Console.WriteLine(book1.GetTitle());
            Console.WriteLine(book2.GetAuthor());
            Console.WriteLine(book2.GetGenre());
            Console.WriteLine(book3.GetGenre());
            Console.WriteLine(book4.GetAuthor());

        }
    }
}
