using LINQ_2;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace LINQ_2
{
    internal class BookComparer : IEqualityComparer<Book>
    {
        public bool Equals(Book? x, Book? y)
            => x is null || y is null
                ? x is null && y is null
                : x.BookId == y.BookId
                  && x.Title == y.Title
                  && x.Genre == y.Genre
                  && x.Price == y.Price
                  && x.CopiesInStock == y.CopiesInStock;

        public int GetHashCode([DisallowNull] Book obj)
            => obj.BookId.GetHashCode() ^ obj.Title.GetHashCode()
               ^ obj.Genre.GetHashCode()
               ^ obj.Price.GetHashCode()
               ^ obj.CopiesInStock.GetHashCode();
    }
}