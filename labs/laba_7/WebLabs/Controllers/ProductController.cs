using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebLabs.Models;

namespace WebLabs.Controllers;

public sealed class ProductController : Controller
{
    public IActionResult Index() => View(Product.Catalog);
    [Authorize]
    public IActionResult UserProducts() => View();
}
