using LibraryERP.Application.Books;
using LibraryERP.Application.Dashboard;
using LibraryERP.Application.Dtos;
using LibraryERP.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.Extensions.Localization;

namespace LibraryERP.Web.Controllers;

public class BooksController : Controller
{
    private readonly BookService _bookService;
    private readonly DashboardService _dashboardService;
    private readonly IStringLocalizer<BooksController> _localizer;

    public BooksController(BookService bookService, DashboardService dashboardService, IStringLocalizer<BooksController> localizer)
    {
        _bookService = bookService;
        _dashboardService = dashboardService;
        _localizer = localizer;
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
        TempData["Success"] = string.Format(_localizer["BookAdded"], dto.Title);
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
        TempData["Success"] = string.Format(_localizer["BookUpdated"], dto.Title);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _bookService.DeleteAsync(id, HttpContext.RequestAborted);
        TempData["Success"] = _localizer["BookRemoved"];
        return RedirectToAction(nameof(Index));
    }
}