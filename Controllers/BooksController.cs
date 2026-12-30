using LibraryERP.Data;
using LibraryERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryERP.Controllers;

public class BooksController : Controller
{
    private readonly LibraryDbContext _db;

    public BooksController(LibraryDbContext db)
    {
        _db = db;
    }

    public IActionResult Index(string? search)
    {
        var query = _db.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(b =>
                EF.Functions.Like(b.Title, $"%{term}%") ||
                EF.Functions.Like(b.Author, $"%{term}%"));
        }

        var books = query.OrderBy(b => b.Title).ToList();
        ViewBag.Search = search;
        return View(books);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Book book)
    {
        if (!ModelState.IsValid)
        {
            return View(book);
        }

        _db.Books.Add(book);
        _db.SaveChanges();
        TempData["Success"] = $"\"{book.Title}\" was added to the inventory.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var book = _db.Books.Find(id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Book book)
    {
        if (!ModelState.IsValid)
        {
            return View(book);
        }

        var existing = _db.Books.Find(book.Id);
        if (existing is null)
        {
            return NotFound();
        }

        // Update only the editable fields; keep stock counters managed by transactions.
        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.Isbn = book.Isbn;
        existing.Category = book.Category;
        existing.Description = book.Description;
        existing.CanBeRented = book.CanBeRented;
        existing.CanBeSold = book.CanBeSold;
        existing.TotalQuantity = book.TotalQuantity;

        _db.SaveChanges();
        TempData["Success"] = $"\"{existing.Title}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var book = _db.Books.Find(id);
        if (book is null)
        {
            return NotFound();
        }

        _db.Books.Remove(book);
        _db.SaveChanges();
        TempData["Success"] = "Book removed from the inventory.";
        return RedirectToAction(nameof(Index));
    }
}