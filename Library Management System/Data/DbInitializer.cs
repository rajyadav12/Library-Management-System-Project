using Library_Management_System.Model;

namespace Library_Management_System.Data
{
    public class DbInitializer
    {
        public static void Initialize(LibraryContext context)
        {
            context.Database.EnsureCreated();

            if (context.Authors.Any())
            {
                return;   // DB has been seeded
            }

            var authors = new Author[]
            {
                new Author { Name = "Author A" },
                new Author { Name = "Author B" }
            };
            foreach (var a in authors)
                context.Authors.Add(a);
            context.SaveChanges();

            var books = new Book[]
            {
                new Book { Title = "Book 1", AuthorId = authors[0].Id },
                new Book { Title = "Book 2", AuthorId = authors[1].Id }
            };
            foreach (var b in books)
                context.Books.Add(b);
            context.SaveChanges();
        }
    }
}
