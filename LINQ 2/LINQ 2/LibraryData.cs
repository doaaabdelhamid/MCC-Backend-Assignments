using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace LINQ_2
{
    public class Book
    {
        public long BookId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public decimal Price { get; set; }
        public int CopiesInStock { get; set; }

        //public override bool Equals(object? obj)
        //{
        //    if (obj is not Book upcoming)
        //        return false;

        //    if (BookId == upcoming.BookId
        //        && Title == upcoming.Title
        //        && Genre == upcoming.Genre
        //        && Price == upcoming.Price
        //        && CopiesInStock == upcoming.CopiesInStock)
        //    {
        //        return true;
        //    }

        //    return false;
        //}

        //public override int GetHashCode()
        //{
        //    return this.BookId.GetHashCode() ^ this.Title.GetHashCode()
        //       ^ this.Genre.GetHashCode()
        //       ^ this.Price.GetHashCode()
        //       ^ this.CopiesInStock.GetHashCode();
        //}

        public override string ToString()
            => $"BookId:{BookId},Title:{Title},Genre :: {Genre},Price:{Price},CopiesInStock:{CopiesInStock}";

    }

    // Create a BookList
    internal static class LibraryData
    {
        public static List<Book> BookList { get; set; }
        static LibraryData()
        {
            BookList = new List<Book>()
            {
                new Book { BookId = 1, Title = "Clean Code", Genre = "Programming", Price = 45.00M, CopiesInStock = 12 },
                new Book { BookId = 2, Title = "The Pragmatic Programmer", Genre = "Programming", Price = 50.00M, CopiesInStock = 8 },
                new Book { BookId = 3, Title = "C# in Depth", Genre = "Programming", Price = 55.5000M, CopiesInStock = 6 },
                new Book { BookId = 4, Title = "Design Patterns", Genre = "Programming", Price = 60.0000M, CopiesInStock = 4 },
                new Book { BookId = 5, Title = "Refactoring", Genre = "Programming", Price = 52.7500M, CopiesInStock = 0 },
                new Book { BookId = 6, Title = "Introduction to Algorithms", Genre = "Programming", Price = 89.9900M, CopiesInStock = 3 },
                new Book { BookId = 7, Title = "A Brief History of Time", Genre = "Science", Price = 18.5000M, CopiesInStock = 20 },
                new Book { BookId = 8, Title = "Cosmos", Genre = "Science", Price = 22.0000M, CopiesInStock = 14 },
                new Book { BookId = 9, Title = "The Selfish Gene", Genre = "Science", Price = 19.9900M, CopiesInStock = 9 },
                new Book { BookId = 10, Title = "Sapiens", Genre = "History", Price = 27.0000M, CopiesInStock = 31 },
                new Book { BookId = 11, Title = "Guns, Germs, and Steel", Genre = "History", Price = 25.5000M, CopiesInStock = 11 },
                new Book { BookId = 12, Title = "The Silk Roads", Genre = "History", Price = 30.0000M, CopiesInStock = 7 },
                new Book { BookId = 13, Title = "Ancient Egypt: A Short History", Genre = "History", Price = 16.2500M, CopiesInStock = 25 },
                new Book { BookId = 14, Title = "The Fall of Constantinople", Genre = "History", Price = 21.0000M, CopiesInStock = 0 },
                new Book { BookId = 15, Title = "Children of the Alley", Genre = "Fiction", Price = 14.0000M, CopiesInStock = 40 },
                new Book { BookId = 16, Title = "The Yacoubian Building", Genre = "Fiction", Price = 15.5000M, CopiesInStock = 33 },
                new Book { BookId = 17, Title = "Palace Walk", Genre = "Fiction", Price = 17.7500M, CopiesInStock = 18 },
                new Book { BookId = 18, Title = "1984", Genre = "Fiction", Price = 12.0000M, CopiesInStock = 0 },
                new Book { BookId = 19, Title = "Brave New World", Genre = "Fiction", Price = 12.5000M, CopiesInStock = 28 },
                new Book { BookId = 20, Title = "The Alchemist", Genre = "Fiction", Price = 11.0000M, CopiesInStock = 60 },
            };
        }
    }
}
