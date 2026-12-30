using LibraryERP.Application.Books;
using LibraryERP.Application.Dashboard;
using LibraryERP.Application.Dtos;
using LibraryERP.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LibraryERP.Web.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;
    private readonly DashboardService _dashboardService;

    public BooksController(BookService bookService, DashboardService dashboardService)
    {
        _bookService = bookService;
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var cancellationToken = HttpContext.RequestAborted;
        var books = await _bookService.SearchAsync(search, cancellationToken);
        var stats = await _dashboardService.GetStatisticsAsync(cancellationToken);

        var model = new DashboardViewModel { Books = books, Stats = stats, Search = search };
        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateBookDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        await _bookService.CreateAsync(dto, HttpContext.RequestAborted);
        TempData["Success"] = $"\"{dto.Title}\" was added to the inventory.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var dto = await _bookService.GetForEditAsync(id, HttpContext.RequestAborted);
        if (dto is null)
        {
            return NotFound();
        }

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateBookDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        await _bookService.UpdateAsync(dto, HttpContext.RequestAborted);
        TempData["Success"] = $"\"{dto.Title}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _bookService.DeleteAsync(id, HttpContext.RequestAborted);
        TempData["Success"] = "Book removed from the inventory.";
        return RedirectToAction(nameof(Index));
    }
}