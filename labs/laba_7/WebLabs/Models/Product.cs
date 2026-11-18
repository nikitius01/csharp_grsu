namespace WebLabs.Models;

public sealed record Product(int Id, string Name, string Description, decimal Price)
{
    public static IReadOnlyList<Product> Catalog { get; } = Array.AsReadOnly<Product>(
    [
        new(1, "Блокнот", "Блокнот в клетку, 80 листов.", 8.90m),
        new(2, "Ручка", "Шариковая ручка с синими чернилами.", 2.50m),
        new(3, "Папка", "Папка для документов формата A4.", 5.20m)
    ]);
}
