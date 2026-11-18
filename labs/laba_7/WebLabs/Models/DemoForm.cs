using System.ComponentModel.DataAnnotations;

namespace WebLabs.Models;

public sealed record ListDemo(int ListItemValue, string ListItemText);

public sealed class DemoForm
{
    public bool Check1 { get; set; }
    public bool Check2 { get; set; }

    [Range(1, 3, ErrorMessage = "Выберите радиокнопку.")]
    public int Choice { get; set; } = 1;

    [Display(Name = "Логин")]
    [StringLength(80)]
    public string? Login { get; set; }

    [Display(Name = "Пароль")]
    [StringLength(128)]
    public string? Password { get; set; }

    [Display(Name = "Элемент списка")]
    [Range(1, 3, ErrorMessage = "Выберите элемент списка.")]
    public int SelectedItem { get; set; } = 1;
}
