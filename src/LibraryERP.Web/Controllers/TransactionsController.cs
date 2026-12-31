using LibraryERP.Application.Abstractions;
using LibraryERP.Application.Transactions;
using LibraryERP.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.Extensions.Localization;

namespace LibraryERP.Web.Controllers;

public class TransactionsController : Controller
{
    private readonly TransactionService _transactionService;
    private readonly IStringLocalizer<TransactionsController> _localizer;

    public TransactionsController(TransactionService transactionService, IStringLocalizer<TransactionsController> localizer)
    {
        _transactionService = transactionService;
        _localizer = localizer;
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
            TempData["Success"] = string.Format(_localizer["BookRented"], quantity, book.Work?.Title);
        }
        catch (DomainException ex)
        {
            TempData["Error"] = LocalizeDomainError(ex);
        }
        catch (NotFoundException)
        {
            TempData["Error"] = _localizer["ErrorBookNotFound"];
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
            TempData["Success"] = string.Format(_localizer["BookReturned"], quantity, book.Work?.Title);
        }
        catch (DomainException ex)
        {
            TempData["Error"] = LocalizeDomainError(ex);
        }
        catch (NotFoundException)
        {
            TempData["Error"] = _localizer["ErrorBookNotFound"];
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
            TempData["Success"] = string.Format(_localizer["BookSold"], quantity, book.Work?.Title);
        }
        catch (DomainException ex)
        {
            TempData["Error"] = LocalizeDomainError(ex);
        }
        catch (NotFoundException)
        {
            TempData["Error"] = _localizer["ErrorBookNotFound"];
        }

        return RedirectToAction("Index", "Books");
    }

    private string LocalizeDomainError(DomainException ex)
    {
        var msg = ex.Message;
        var title = ExtractTitle(msg);

        if (msg.Contains("is not available for rental"))
            return string.Format(_localizer["ErrorNotAvailableForRental"], title);
        if (msg.Contains("is not available for sale"))
            return string.Format(_localizer["ErrorNotAvailableForSale"], title);
        if (msg.Contains("quantity must be at least 1"))
            return _localizer["ErrorQuantityMustBeAtLeastOne"];
        if (msg.Contains("Only"))
            return string.Format(_localizer["ErrorInsufficientCopies"], title);
        return _localizer["ErrorOperationFailed"];
    }

    private static string ExtractTitle(string msg)
    {
        var start = msg.IndexOf('"');
        var end = msg.LastIndexOf('"');
        if (start >= 0 && end > start)
        {
            return msg.Substring(start + 1, end - start - 1);
        }
        return string.Empty;
    }
}
