using Microsoft.AspNetCore.Mvc;

namespace LibraryERP.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Books");

    public IActionResult Error() => View();
}