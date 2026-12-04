using System.Drawing;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;
using static LINQ_2.LibraryData;
namespace LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Ordering
            // 1. Order the books by price, lowest to highest.
            // Fleunt Syntax
            var orderByPrice = BookList.OrderBy(b => b.Price);
            foreach (var book in orderByPrice)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var OrderByPrice = from b in BookList
                               orderby b.Price
                               select b;  
            foreach (var book in OrderByPrice)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 2. Order the books by CopiesInStock descending; on ties, order by price ascending.
            // Fluent Syntax
            var copiesInStockDesc = BookList.OrderByDescending(b => b.CopiesInStock).ThenBy(b => b.Price);
            foreach(var book in copiesInStockDesc)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var CopiesInStockDesc = from b in BookList
                                    orderby b.CopiesInStock descending, b.Price
                                    select b; 
            foreach(var book in CopiesInStockDesc)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 3. Order the books by Genre, then by Title.
            // Fluent Syntax
            var bookByGenre = BookList.OrderBy(b=> b.Genre).ThenBy(b => b.Title);
            foreach(var book in bookByGenre)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var BookByGenre = from b in BookList
                              orderby b.Genre, b.Title
                              select b;
            foreach (var book in BookByGenre)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            #endregion

            #region Element Operators
            // 4.Get the first book priced above 50.
            // Fleunt Syntax
            var bookAbove50 = BookList.First(b => b.Price > 50);
            Console.WriteLine(bookAbove50);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var BookAbove50 = (from b in BookList
                               where b.Price > 50
                               select b).First();
            Console.WriteLine(BookAbove50);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 5. Get the last book with CopiesInStock = 0, and handle the not-found case without throwing an exception.
            // Fleunt Synttax
            var zeroCopiesInStock = BookList.LastOrDefault(b => b.CopiesInStock==0);
            Console.WriteLine(zeroCopiesInStock?.ToString() ?? "Not Found");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var ZeroCopiesInStock = (from b in BookList
                                     where b.CopiesInStock == 0
                                     select b).LastOrDefault();
            Console.WriteLine(ZeroCopiesInStock?.ToString() ?? "Not Found");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 6. Try Single() with a condition that matches more than one book. Explain in a comment why the exception occurs, then fix the code so it works.

            //var wrong = BookList.Single(b => b.Price > 50); // Throws InvalidOperationException

            
             // Single() expects one element to match the condition.
             // It throws if no element matches, and also if more than one element matches.
             // Here many books are priced above 50, so the exception occurs.
             // SingleOrDefault() would not fix it, because it also throws on more than one match.
             // Fix: use a condition that matches only one book.

            // Fleunt Syntax
            var fleunt = BookList.Single(b => b.BookId==4);
            Console.WriteLine(fleunt);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var query = (from b in BookList
                         where b.BookId==4
                         select b).Single();
            Console.WriteLine(query);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 7. Try First() on an empty List<Book>, then fix it with FirstOrDefault().
            List<Book> emptyList = new();
            // var wrong = emptyList.First();  // // Throws InvalidOperationException, the sequence has no elements

            // Fleunt Syntax
            var fix = emptyList.FirstOrDefault();
            Console.WriteLine(fix);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var Fix = (from b in emptyList
                      select b).FirstOrDefault();
            Console.WriteLine(Fix);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            #endregion

            #region Casting
            // 8. Convert the out-of-stock books to a Dictionary<long, string> (Key = BookId, Value = Title).
            // Fleunt Syntax
            Dictionary<long, string> outOfStock = BookList.Where(b => b.CopiesInStock == 0)
                                                 .ToDictionary(b => b.BookId, b => b.Title);
            foreach (var book in outOfStock)
            {
                Console.WriteLine($"Key: {book.Key} :: Value: {book.Value}");
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            Dictionary<long, string> OutOfStock = (from b in BookList
                                                   where b.CopiesInStock == 0
                                                   select b).ToDictionary(b => b.BookId, b => b.Title);
            foreach(var book in OutOfStock)
            {
                Console.WriteLine($"Key: {book.Key} :: Value: {book.Value}");
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 9. Convert the distinct Genre names to a HashSet<string>.
            // Fleunt Syntax
            HashSet<string> genreNames = BookList.Select(b => b.Genre).ToHashSet();
            foreach(var genre in genreNames)
            {
                Console.WriteLine(genre);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            HashSet<string> GenreNames = (from b in BookList
                                          select b.Genre).ToHashSet();
            foreach (var genre in GenreNames)
            {
                Console.WriteLine(genre);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();
            #endregion

            #region Aggregate
            // 10. Count the books whose CopiesInStock is less than 5.
            // Fluent Syntax
            var copiesInStockBelow5 = BookList.Count(b => b.CopiesInStock < 5);
            Console.WriteLine(copiesInStockBelow5);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var CopiesInStockBelow5 = (from b in BookList
                                       where b.CopiesInStock < 5
                                       select b).Count();
            Console.WriteLine(CopiesInStockBelow5);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 11. Find the most and least expensive book (use MaxBy and MinBy).
            // Fleunt Syntax
            var maxPrice = BookList.MaxBy(b=>b.Price);
            var minPrice = BookList.MinBy(b=>b.Price);
            Console.WriteLine(maxPrice);
            Console.WriteLine(minPrice);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var MaxPrice = (from b in BookList
                           select b).MaxBy(b=>b.Price);
            var MinPrice = (from b in BookList
                            select b).MinBy(b=>b.Price);
            Console.WriteLine(MaxPrice);
            Console.WriteLine(MinPrice);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 12. Find the average book price for each Genre.
            // Fleunt Syntax
            var avgPrice = BookList.GroupBy(b => b.Genre).Select(g => 
                           new { Genre = g.Key, AveragePrice = Math.Round(g.Average(b => b.Price), 2) }); 
            foreach (var book in avgPrice)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var AvgPrice = from b in BookList
                            group b by b.Genre
                            into g
                            select new { Genre = g.Key, AveragePrice = Math.Round(g.Average(b => b.Price), 2) };
            foreach (var book in AvgPrice)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 13. Compute the total value of the whole inventory (Price * CopiesInStock).
            // Fleunt Syntax
            var totalValue = BookList.Sum(b => b.Price * b.CopiesInStock);
            Console.WriteLine(totalValue);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var TotalValue = (from b in BookList
                             select b.Price * b.CopiesInStock).Sum();
            Console.WriteLine(TotalValue);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 14. Using Aggregate, join the titles of the first 3 books into one string: Title1 | Title2 | Title3.
            // Fleunt Syntax
            var first3Books = BookList.Take(3).Select(b => b.Title)
                             .Aggregate((str1, str2) => $"{str1}|{str2}");
            Console.WriteLine(first3Books);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Qyery Syntax
            var First3Books = (from b in BookList
                              select b.Title).Take(3)
                              .Aggregate((str1, str2) => $"{str1} | {str2}");
            Console.WriteLine(First3Books);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();
            #endregion

            #region Generation
            // 15. Using Enumerable.Range, generate the numbers 1 to 100 and print only the even numbers divisible by 5.
            // Fleunt Syntax 
            var evenNumbers = Enumerable.Range(1, 100)
                             .Where(n => n % 2 == 0 && n % 5 == 0);
            Console.WriteLine(string.Join(" ", evenNumbers));

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var EvenNumbers = from n in Enumerable.Range(1, 100)
                              where n % 2 == 0 && n % 5 == 0
                              select n;
            Console.WriteLine(string.Join(" ", EvenNumbers));

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 16. Using Enumerable.Repeat, create an array containing the word "LINQ" repeated 5 times.
            // Fleunt Syntax
            string[] linq = Enumerable.Repeat("LINQ", 5).ToArray();
            Console.WriteLine(string.Join(" ", linq));

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            string[] Linq = (from word in Enumerable.Repeat("LINQ", 5)
                             select word).ToArray();
            Console.WriteLine(string.Join(" ", Linq));

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();
            #endregion

            #region Set Operators
            // 17.Given the sequences below, print Union, Intersect, Except and Concat, and write a comment explaining the difference between Union and Concat.
            var seq1 = Enumerable.Range(0, 20);
            var seq2 = Enumerable.Range(10, 20);

            //Union()  : combines the two sequences and removes the duplicates(union in SQL)
            //Concat() : combines the two sequences and keeps the duplicates(union all in SQL)

            // Fleunt Syntax
            Console.WriteLine($"Union     : {string.Join(" ", seq1.Union(seq2))}");
            Console.WriteLine($"Intersect : {string.Join(" ", seq1.Intersect(seq2))}");
            Console.WriteLine($"Except    : {string.Join(" ", seq1.Except(seq2))}");
            Console.WriteLine($"Concat    : {string.Join(" ", seq1.Concat(seq2))}");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var first = from n in seq1 select n;
            var second = from n in seq2 select n;

            Console.WriteLine($"Union     : {string.Join(" ", first.Union(second))}");
            Console.WriteLine($"Intersect : {string.Join(" ", first.Intersect(second))}");
            Console.WriteLine($"Except    : {string.Join(" ", first.Except(second))}");
            Console.WriteLine($"Concat    : {string.Join(" ", first.Concat(second))}");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 18. Create two book lists that contain books identical in every property. Try a plain Intersect, explain
            // why the result is empty, then fix it with a custom IEqualityComparer<Book>.

            var list1 = new List<Book>()
            {
                new Book { BookId = 1, Title = "Clean Code", Genre = "Programming", Price = 45.00M, CopiesInStock = 12 },
                new Book { BookId = 2, Title = "The Pragmatic Programmer", Genre = "Programming", Price = 50.00M, CopiesInStock = 8 }
            };

            var list2 = new List<Book>()
            {
                new Book { BookId = 1, Title = "Clean Code", Genre = "Programming", Price = 45.00M, CopiesInStock = 12 },
                new Book { BookId = 2, Title = "The Pragmatic Programmer", Genre = "Programming", Price = 50.00M, CopiesInStock = 8 }
            };

            var plain = list1.Intersect(list2);
            Console.WriteLine($"Plain Intersect Count: {plain.Count()}");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // The result is empty because Book is a class (reference type) and it doesn't override
            // Equals() and GetHashCode(), so the comparison is based on the references, not the values.
            // Every "new Book" is a different object in the heap, even if all the properties are the same.

            // Fleunt Syntax
            var identicalBooks = list1.Intersect(list2, new BookComparer());
            foreach (var book in identicalBooks)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax 
            var IdenticalBooks = (from b in list1 select b)
                                .Intersect(from b in list2
                                 select b, new BookComparer());
            foreach(var book in IdenticalBooks)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 19. Solve the same problem using IntersectBy on BookId.
            // Fleunt Syntax 
            var intersectById = list1.IntersectBy(list2.Select(b => b.BookId), b => b.BookId);
            foreach(var book in intersectById)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var IntersectById = (from b in list1 select b).IntersectBy(from b in list2 select b.BookId, b => b.BookId);
            foreach (var book in IntersectById)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();
            #endregion

            #region Quantifiers & Zip
            // 20. Is there any book with price 0? Are all books priced above 0?
            // Fleunt Syyntax
            var anyFree = BookList.Any(b => b.Price == 0);
            var allPaid = BookList.All(b => b.Price > 0);

            Console.WriteLine($"Any book with price 0: {anyFree}");
            Console.WriteLine($"Any book priced above 0: {allPaid}");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var AnyFree = (from b in BookList select b.Price).Any(price => price == 0);
            var AllPaid = (from b in BookList select b.Price).All(price => price > 0);

            Console.WriteLine($"Any book with price 0: {AnyFree}");
            Console.WriteLine($"Any book priced above 0: {AllPaid}");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 21. Are there any out-of-stock books? Is every "Programming" book in stock?
            // Fleunt Syntax 
            var anyOut = BookList.Any(b => b.CopiesInStock == 0);
            var allProg = BookList.Where(b => b.Genre == "Programming").All(b => b.CopiesInStock > 0);

            Console.WriteLine($"Any out-of-stock books: {anyOut}");
            Console.WriteLine($"All programming books in stock: {allProg}");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var AnyOut = (from b in BookList
                          where b.CopiesInStock == 0
                          select b).Any();
            var AllProg = (from b in BookList
                           where b.Genre == "Programming"
                           select b).All(b => b.CopiesInStock > 0);

            Console.WriteLine($"Any out-of-stock books: {AnyOut}");
            Console.WriteLine($"All programming books in stock: {AllProg}");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 22. Given the arrays below, use all 3 overloads of Zip and inspect the results. Why does Mona not appear ?
            string[] names = { "Omar", "Salma", "Youssef", "Mona" };
            int[] grades = { 90, 85, 70 };
            string[] tracks = { ".NET", "Web", "AI" };

            // Mona doesn't appear because Zip() merges the elements by their position, and it stops
            // when the shortest sequence ends. names has 4 elements, but grades and tracks have only 3.

            // Zip has no keyword in Query Syntax.

            // 1st overload :  returns tuples of 2 
            var zip1 = names.Zip(grades);
            foreach (var item in zip1)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 2nd overload : returns tuples of 3
            var zip2 = names.Zip(grades, tracks);
            foreach (var item in zip2)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 3rd overload : takes a result selector
            var zip3 = names.Zip(grades, (name, grade) => $"{name} - {grade}");
            foreach (var item in zip3)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            #endregion

            #region Grouping
            // 23. Group the books by Genre and display each Genre with its books beneath it.
            // Fleunt Syntax
            var bookGenre = BookList.GroupBy(b => b.Genre);
            foreach (var genre in bookGenre)
            {
                Console.WriteLine(genre.Key);
                foreach (var book in genre)
                {
                    Console.WriteLine(book);
                }
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var BookGenre = from b in BookList
                            group b by b.Genre;
            foreach (var genre in BookGenre)
            {
                Console.WriteLine(genre.Key);
                foreach(var book in genre)
                {
                    Console.WriteLine(book);
                }
                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 24. Display the Genres with more than 3 in-stock books (CopiesInStock > 0) using group by .... into.
            // Fleunt Syntax 
            var above3InStock = BookList.Where(b => b.CopiesInStock > 0)
                               .GroupBy(b => b.Genre)
                               .Where(g => g.Count() > 3);
            foreach (var genre in above3InStock)
            {
                Console.WriteLine(genre.Key);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var Above3InStock =from b in BookList
                               where b.CopiesInStock > 0
                               group b by b.Genre
                               into Genre
                               where Genre.Count() > 3
                               select Genre;
            foreach(var genre in Above3InStock)
            {
                Console.WriteLine(genre.Key);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 25. For each Genre, display the Genre name, the number of books and the highest price in an anonymous type.
            // Fleunt Syntax 
            var genreInfo = BookList.GroupBy(b => b.Genre)
                           .Select(g => new { Genre = g.Key, Count = g.Count(), HighestPrice = g.Max(b => b.Price) });
            foreach (var genre in genreInfo)
            {
                Console.WriteLine(genre);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var GenreInfo = from b in BookList
                            group b by b.Genre
                            into g
                            select new { Genre = g.Key, Count = g.Count(), HighestPrice = g.Max(b => b.Price) };
            foreach (var genre in GenreInfo)
            {
                Console.WriteLine(genre);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();
            #endregion

            #region Partitioning (Pagination)
            // 26. Get the first 3 out-of-stock books
            // Fleunt Syntax
            var out_Of_Stock = BookList.Where(b => b.CopiesInStock == 0).Take(3);
            foreach (var book in  out_Of_Stock)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var Out_Of_Stock = (from b in BookList
                                where b.CopiesInStock == 0
                                select b).Take(3);
            foreach(var book in Out_Of_Stock)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 27. Build a pagination method using Skip and Take, and test it on pages 1, 2 and 3:
            // The method (GetPage()) is written below Main()
            int pageSize = 5;

            // Fluent Syntax
            var page1 = GetPage(BookList, 1, pageSize);
            var page2 = GetPage(BookList, 2, pageSize);
            var page3 = GetPage(BookList, 3, pageSize);

            Console.WriteLine("Page 1:");
            foreach (var book in page1)
                Console.WriteLine(book);
                Console.WriteLine();

            Console.WriteLine("Page 2:");
            foreach (var book in page2)
                Console.WriteLine(book);
                Console.WriteLine();

            Console.WriteLine("Page 3:");
            foreach (var book in page3)
                Console.WriteLine(book);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var source = from b in BookList select b;

            Console.WriteLine("Page 1:");
            foreach (var book in GetPage(source, 1, pageSize))
                Console.WriteLine(book);
                Console.WriteLine();

            Console.WriteLine("Page 2:");
            foreach (var book in GetPage(source, 2, pageSize))
                Console.WriteLine(book);
                Console.WriteLine();

            Console.WriteLine("Page 3:");
            foreach (var book in GetPage(source, 3, pageSize))
                Console.WriteLine(book);

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 28. Given int[] Numbers = { 6, 5, 2, 4, 9, 8, 7, 3, 1, 0 };
            //• Use TakeWhile to take elements until you hit a number less than its index.
            //• Use SkipWhile with the same condition.
            //• Explain the difference between them in a comment.
            int[] Numbers = { 6, 5, 2, 4, 9, 8, 7, 3, 1, 0 };

            // TakeWhile() takes the elements from the beginning as long as the condition is true,
            // and stops at the first element that fails(even if later elements fit the condition).

            // SkipWhile() skips the elements as long as the condition is true, then returns the first
            // element that fails and ALL the elements after it.

            // With the same condition, TakeWhile + SkipWhile = the whole sequence

            // TakeWhile and SkipWhile have no keywords in Query Syntax.

            // Fleunt Syntax 
            var taken = Numbers.TakeWhile((number, index) => number >= index);
            var skipped = Numbers.SkipWhile((number, index) => number >= index);

            Console.WriteLine($"TakeWhile : {string.Join(" ", taken)}");
            Console.WriteLine($"SkipWhile : {string.Join(" ", skipped)}");

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            #endregion

            #region Bonus
            // 32. Write one query that returns the 3 most expensive in-stock books in each Genre.
            // Fleunt Syntax 
            var mostExpensive = BookList.Where(b => b.CopiesInStock > 0)
                           .GroupBy(b => b.Genre)
                           .SelectMany(g => g.OrderByDescending(b => b.Price).Take(3));
            foreach (var book in mostExpensive)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // Query Syntax
            var MostExpensive = from b in BookList
                                where b.CopiesInStock > 0
                                group b by b.Genre
                                into g
                                from top in g.OrderByDescending(x => x.Price).Take(3)
                                select top;
            foreach (var book in MostExpensive)
            {
                Console.WriteLine(book);
            }

            Console.WriteLine();
            Console.WriteLine("=============================================================");
            Console.WriteLine();

            // 33. Explain in a comment the difference between Deferred Execution and Immediate Execution, with an
            // example of each from the questions above.

            // Deferred Execution: the query runs only when we iterate over it (foreach).
            //  Example (Q1): var orderByPrice = BookList.OrderBy(b => b.Price);

            // Immediate Execution: the query runs at once and stores the result.
            // Example (Q10): var copiesInStockBelow5 = BookList.Count(b => b.CopiesInStock < 5);

            #endregion
        }

        static IEnumerable<Book> GetPage(IEnumerable<Book> books, int pageNumber, int pageSize)
            => books.Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize);
    }
}