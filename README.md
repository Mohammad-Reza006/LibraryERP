# Library & Inventory Management

A web-based library management prototype built with **ASP.NET Core MVC (.NET 10)** and
**Entity Framework Core (SQLite)**. It manages books, inventory and rental/sale transactions
with permanent storage.

> This is an early prototype focused only on Library & Inventory Management.
> CRM, accounting, device pool and payment modules are intentionally out of scope.

## Features

- Modern, clean and responsive dashboard (original design preserved)
- Book registration, edit and delete with server-side validation
- Search by title or author
- A book can be **rentable**, **sellable**, or **both** (independent options)
- Inventory tracking: Total, Rented, Sold and calculated Available quantities
- Transactions: **Rent**, **Return** and **Sell**, each recorded with date, book, quantity and type
- Transaction history page
- SQLite database via EF Core — data persists after restarting
- Sample books seeded only when the database is empty

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (verified with 10.0.100)

## How to run

From the project directory:

```powershell
dotnet restore
dotnet run
```

Then open the URL printed in the console (default: `http://localhost:5080`).

The SQLite database file `library.db` is created automatically on first run and seeded
with sample books. It is reused on subsequent runs.

### Build only

```powershell
dotnet build
```

## Business rules enforced

- Cannot rent more copies than available.
- Cannot sell more copies than available.
- Returning increases available stock; selling permanently decreases it.
- `AvailableQuantity = TotalQuantity - RentedQuantity - SoldQuantity` (never negative).

## Project structure

```
LibraryERP/
├── Program.cs                         # DI, DbContext, EnsureCreated, seed
├── LibraryERP.csproj
├── appsettings.json                   # SQLite connection string
├── Controllers/
│   ├── BooksController.cs             # List, search, create, edit, delete
│   └── TransactionsController.cs      # Rent, return, sell, history
├── Models/
│   ├── Book.cs                        # CanBeRented/CanBeSold + stock fields
│   ├── Transaction.cs                 # Transaction record
│   └── TransactionType.cs             # Rental / Return / Sale
├── Data/
│   ├── LibraryDbContext.cs            # EF Core context
│   └── LibrarySeeder.cs               # Seeds only when empty
├── Views/
│   ├── Shared/_Layout.cshtml
│   ├── Books/{Index,Create,Edit}.cshtml
│   └── Transactions/Index.cshtml
└── wwwroot/css/site.css
```

## Notes

- Data is stored in `library.db` (SQLite). Delete that file to reset to a fresh seed.
- Server-side validation uses DataAnnotations; client-side validation is omitted to avoid CDN dependencies.