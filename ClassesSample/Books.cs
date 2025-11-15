using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ClassesSample
{
    //the ability to search specific properties of a book
    //book id
    //book title
    //book author
    //book genre


    internal class Books
    {

        private int _BookId = 0;
        private string[] _BookTitle = new string [1];
        private string _BookAuthor = "";
        private string _BookGenre = "";
        private Random _rnd = new Random();

        public Books(string Title, string Author, string Genre)
        {
            _BookId = _rnd.Next(1000000);
            _BookTitle[0] = Title;
            _BookAuthor = Author;
            _BookGenre = Genre;

            Console.WriteLine($"Book Recorded: ID {_BookId}, Title: {Title}");

        }

        public Books(int ID, string Title, string Author, string Genre)
        {
            _BookId = ID;
            _BookTitle[0] = Title;
            _BookAuthor = Author;
            _BookGenre = Genre;
            Console.WriteLine($"Book Recorded: ID {ID}, Title: {Title}, Author: {Author}, Genre: {GetGenre()}");
        }


        public string GetTitle()
        {
            return _BookTitle[0];
        }

        public string GetAuthor()
        {
            return _BookAuthor;
        }

        public string GetGenre()
        {
            switch (_BookGenre)
            {
                case "f":
                case "F":
                    return "Fiction";
                case "n":
                case "N":
                    return "Non-Fiction";
                case "s":
                case "S":
                    return "Science Fiction";
                case "r":
                case "R":
                    return "Romance";
                case "m":
                case "M":
                    return "Magic / Fantasy";
                default:
                    return "Unknown Genre";
            }

        }

        public string GetID()
        {
            string temp = _BookId.ToString();

            while (temp.Length < 6)
                temp = "0" + temp;

            return temp;

        }


    }
}
