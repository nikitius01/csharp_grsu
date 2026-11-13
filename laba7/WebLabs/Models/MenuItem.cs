namespace WebLabs.Models;

public sealed record MenuItem(
    string Text, string Controller = "", string Action = "Index", string Area = "", string Page = "", bool Active = false)
{
    public bool IsPage => Page.Length > 0;
}
