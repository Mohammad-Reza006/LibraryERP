using LibraryERP.Application.Abstractions;
using LibraryERP.Application.Transactions;
using LibraryERP.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace LibraryERP.Web.Controllers;

public class TransactionsController : Controller
{
    private readonly TransactionService _transactionService;

    public TransactionsController(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public async Task<IActionResult> Index()
    {
        var transactions = await _transactionService.GetHistoryAsync(HttpContext.RequestAborted);
        return View(transactions);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int bookId, int quantity)
    {
        try
        {
            var book = await _transactionService.RentAsync(bookId, quantity, HttpContext.RequestAborted);
            TempData["Success"] = $"Rented {quantity} copy(ies) of \"{book.Work?.Title}\".";
        }
        catch (DomainException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (NotFoundException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index", "Books");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int bookId, int quantity)
    {
        try
        {
            var book = await _transactionService.ReturnAsync(bookId, quantity, HttpContext.RequestAborted);
            TempData["Success"] = $"Returned {quantity} copy(ies) of \"{book.Work?.Title}\".";
        }
        catch (DomainException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (NotFoundException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index", "Books");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sell(int bookId, int quantity)
    {
        try
        {
            var book = await _transactionService.SellAsync(bookId, quantity, HttpContext.RequestAborted);
            TempData["Success"] = $"Sold {quantity} copy(ies) of \"{book.Work?.Title}\".";
        }
        catch (DomainException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (NotFoundException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index", "Books");
    }
}
