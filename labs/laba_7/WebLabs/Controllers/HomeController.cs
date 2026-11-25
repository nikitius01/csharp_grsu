using Microsoft.AspNetCore.Mvc;

namespace WebLabs.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index() => View();
}
