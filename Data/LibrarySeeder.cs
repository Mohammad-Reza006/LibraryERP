using LibraryERP.Models;

namespace LibraryERP.Data;

public static class LibrarySeeder
{
    public static void SeedIfEmpty(LibraryDbContext db)
    {
        if (db.Books.Any())
        {
            return;
        }

        var samples = new[]
        {
            new Book { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Isbn = "9780135957059", Category = "Technology", Description = "From journeyman to master.", CanBeRented = true, CanBeSold = true, TotalQuantity = 12 },
            new Book { Title = "Clean Code", Author = "Robert C. Martin", Isbn = "9780132350884", Category = "Technology", Description = "A handbook of agile software craftsmanship.", CanBeRented = false, CanBeSold = true, TotalQuantity = 8 },
            new Book { Title = "1984", Author = "George Orwell", Isbn = "9780451524935", Category = "Fiction", Description = "Dystopian classic.", CanBeRented = true, CanBeSold = false, TotalQuantity = 15 },
            new Book { Title = "To Kill a Mockingbird", Author = "Harper Lee", Isbn = "9780061120084", Category = "Fiction", Description = "Classic novel of the American South.", CanBeRented = true, CanBeSold = true, TotalQuantity = 10 },
            new Book { Title = "Sapiens", Author = "Yuval Noah Harari", Isbn = "9780062316097", Category = "History", Description = "A brief history of humankind.", CanBeRented = false, CanBeSold = true, TotalQuantity = 20 },
            new Book { Title = "Atomic Habits", Author = "James Clear", Isbn = "9780735211292", Category = "Self-Help", Description = "Tiny changes, remarkable results.", CanBeRented = false, CanBeSold = true, TotalQuantity = 25 },
            new Book { Title = "The Hobbit", Author = "J.R.R. Tolkien", Isbn = "9780547928227", Category = "Fantasy", Description = "There and back again.", CanBeRented = true, CanBeSold = true, TotalQuantity = 6 },
            new Book { Title = "Design Patterns", Author = "Erich Gamma", Isbn = "9780201633610", Category = "Technology", Description = "Elements of reusable object-oriented software.", CanBeRented = true, CanBeSold = false, TotalQuantity = 4 },
        };

        db.Books.AddRange(samples);
        db.SaveChanges();
    }
}