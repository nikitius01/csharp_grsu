using Microsoft.AspNetCore.Mvc;
using WebLabs.Models;

namespace WebLabs.Controllers;

public sealed class ProductController : Controller
{
    public IActionResult Index() => View(Product.Catalog);
    public IActionResult UserProducts() => View();
}
