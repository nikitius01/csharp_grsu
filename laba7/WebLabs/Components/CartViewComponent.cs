using Microsoft.AspNetCore.Mvc;

namespace WebLabs.Components;

public sealed class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
