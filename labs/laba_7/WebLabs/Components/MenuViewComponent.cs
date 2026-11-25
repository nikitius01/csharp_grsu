using Microsoft.AspNetCore.Mvc;
using WebLabs.Models;

namespace WebLabs.Components;

public sealed class MenuViewComponent : ViewComponent
{
    private static readonly MenuItem[] Items =
    [
        new("Главная", Controller: "Home"),
        new("Расписание", Controller: "Schedule"),
        new("Администрирование", Area: "Admin", Page: "/Index")
    ];

    public IViewComponentResult Invoke()
    {
        var route = ViewContext.RouteData.Values;
        var area = route["area"]?.ToString() ?? "";
        var controller = route["controller"]?.ToString();

        return View(Items.Where(item => item.Area != "Admin" || HttpContext.User.IsInRole("admin")).Select(item => item with
        {
            Active = string.Equals(item.Area, area, StringComparison.OrdinalIgnoreCase)
                && (item.IsPage || string.Equals(item.Controller, controller, StringComparison.OrdinalIgnoreCase))
        }).ToArray());
    }
}
