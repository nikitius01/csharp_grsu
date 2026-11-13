using Microsoft.AspNetCore.Mvc;

namespace WebLabs.Controllers;

public sealed class CartController : Controller
{
    public IActionResult Index() => View();
}
