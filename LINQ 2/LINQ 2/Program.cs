namespace LINQ_2
{
    public class Book
    {
        public long BookId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public decimal Price { get; set; }
        public int CopiesInStock { get; set; }
        public override string ToString() =>
            $"[{BookId}] {Title} | Genre: {Genre} | Price: {Price:0.00} | Stock: {CopiesInStock}";
    }
    // Create a BookList
    internal static class BookData
    {
        public static List<Book> Create() => new()
    {
        new Book { BookId = 1,  Title = "Clean Code",               Genre = "Programming", Price = 45.50m, CopiesInStock = 12 },
        new Book { BookId = 2,  Title = "The Pragmatic Programmer", Genre = "Programming", Price = 52.00m, CopiesInStock = 8  },
        new Book { BookId = 3,  Title = "C# in Depth",              Genre = "Programming", Price = 60.00m, CopiesInStock = 0  },
        new Book { BookId = 4,  Title = "Design Patterns",          Genre = "Programming", Price = 75.25m, CopiesInStock = 3  },
        new Book { BookId = 5,  Title = "Refactoring",              Genre = "Programming", Price = 58.90m, CopiesInStock = 6  },
        new Book { BookId = 6,  Title = "Cosmos",                   Genre = "Science",     Price = 18.99m, CopiesInStock = 20 },
        new Book { BookId = 7,  Title = "A Brief History of Time",  Genre = "Science",     Price = 22.50m, CopiesInStock = 15 },
        new Book { BookId = 8,  Title = "The Selfish Gene",         Genre = "Science",     Price = 19.75m, CopiesInStock = 0  },
        new Book { BookId = 9,  Title = "Sapiens",                  Genre = "Science",     Price = 30.00m, CopiesInStock = 9  },
        new Book { BookId = 10, Title = "1984",                     Genre = "Fiction",     Price = 12.99m, CopiesInStock = 25 },
        new Book { BookId = 11, Title = "Brave New World",          Genre = "Fiction",     Price = 14.60m, CopiesInStock = 18 },
        new Book { BookId = 12, Title = "The Alchemist",            Genre = "Fiction",     Price = 11.25m, CopiesInStock = 0  },
        new Book { BookId = 13, Title = "Dune",                     Genre = "Fiction",     Price = 16.80m, CopiesInStock = 7  },
        new Book { BookId = 14, Title = "Guns Germs and Steel",     Genre = "History",     Price = 28.40m, CopiesInStock = 4  },
        new Book { BookId = 15, Title = "The Silk Roads",           Genre = "History",     Price = 33.10m, CopiesInStock = 2  },
        new Book { BookId = 16, Title = "SPQR",                     Genre = "History",     Price = 35.60m, CopiesInStock = 5  },
    };
    }

    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
}
