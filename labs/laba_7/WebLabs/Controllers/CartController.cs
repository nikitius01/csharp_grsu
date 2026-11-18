using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebLabs.Controllers;

[Authorize]
public sealed class CartController : Controller
{
    public IActionResult Index() => View();
}
