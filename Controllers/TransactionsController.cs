using LibraryERP.Data;
using LibraryERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryERP.Controllers;

public class TransactionsController : Controller
{
    private readonly LibraryDbContext _db;

    public TransactionsController(LibraryDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var transactions = _db.Transactions
            .Include(t => t.Book)
            .AsNoTracking()
            .OrderByDescending(t => t.Date)
            .ToList();

        return View(transactions);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Rent(int bookId, int quantity)
    {
        var book = _db.Books.Find(bookId);
        if (book is null)
        {
            return NotFound();
        }

        if (!book.CanBeRented)
        {
            TempData["Error"] = $"\"{book.Title}\" is not available for rental.";
            return RedirectToAction("Index", "Books");
        }

        if (quantity < 1)
        {
            TempData["Error"] = "Rental quantity must be at least 1.";
            return RedirectToAction("Index", "Books");
        }

        if (quantity > book.AvailableQuantity)
        {
            TempData["Error"] = $"Cannot rent {quantity} copies of \"{book.Title}\". Only {book.AvailableQuantity} available.";
            return RedirectToAction("Index", "Books");
        }

        book.RentedQuantity += quantity;
        _db.Transactions.Add(new Transaction { BookId = book.Id, Type = TransactionType.Rental, Quantity = quantity });
        _db.SaveChanges();

        TempData["Success"] = $"Rented {quantity} copy(ies) of \"{book.Title}\".";
        return RedirectToAction("Index", "Books");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Return(int bookId, int quantity)
    {
        var book = _db.Books.Find(bookId);
        if (book is null)
        {
            return NotFound();
        }

        if (quantity < 1)
        {
            TempData["Error"] = "Return quantity must be at least 1.";
            return RedirectToAction("Index", "Books");
        }

        if (quantity > book.RentedQuantity)
        {
            TempData["Error"] = $"Cannot return {quantity} copies of \"{book.Title}\". Only {book.RentedQuantity} rented.";
            return RedirectToAction("Index", "Books");
        }

        book.RentedQuantity -= quantity;
        _db.Transactions.Add(new Transaction { BookId = book.Id, Type = TransactionType.Return, Quantity = quantity });
        _db.SaveChanges();

        TempData["Success"] = $"Returned {quantity} copy(ies) of \"{book.Title}\".";
        return RedirectToAction("Index", "Books");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sell(int bookId, int quantity)
    {
        var book = _db.Books.Find(bookId);
        if (book is null)
        {
            return NotFound();
        }

        if (!book.CanBeSold)
        {
            TempData["Error"] = $"\"{book.Title}\" is not available for sale.";
            return RedirectToAction("Index", "Books");
        }

        if (quantity < 1)
        {
            TempData["Error"] = "Sale quantity must be at least 1.";
            return RedirectToAction("Index", "Books");
        }

        if (quantity > book.AvailableQuantity)
        {
            TempData["Error"] = $"Cannot sell {quantity} copies of \"{book.Title}\". Only {book.AvailableQuantity} available.";
            return RedirectToAction("Index", "Books");
        }

        book.SoldQuantity += quantity;
        _db.Transactions.Add(new Transaction { BookId = book.Id, Type = TransactionType.Sale, Quantity = quantity });
        _db.SaveChanges();

        TempData["Success"] = $"Sold {quantity} copy(ies) of \"{book.Title}\".";
        return RedirectToAction("Index", "Books");
    }
}