using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebLabs.Models;

namespace WebLabs.Controllers;

public sealed class HomeController : Controller
{
    private static readonly ListDemo[] Options = [new(1, "Элемент 1"), new(2, "Элемент 2"), new(3, "Элемент 3")];

    [HttpGet]
    public IActionResult Index() => ShowDemo(new DemoForm());

    [HttpPost]
    public IActionResult Index(DemoForm form)
    {
        form.Password = null;

        if (ModelState.IsValid)
            ViewData["Submitted"] = $"Получено значение select: {form.SelectedItem}";

        return ShowDemo(form);
    }

    [HttpGet]
    public IActionResult Hello() => View();

    private IActionResult ShowDemo(DemoForm form)
    {
        ViewData["Text"] = "Лабораторная работа №2";
        ViewData["List"] = new SelectList(Options, nameof(ListDemo.ListItemValue), nameof(ListDemo.ListItemText));
        return View(nameof(Index), form);
    }
}
