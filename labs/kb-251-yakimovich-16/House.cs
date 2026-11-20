using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class House
{
    private readonly List<Room> rooms = new();

    public void Add(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);

        rooms.Add(room);
    }

    public Room this[int index] => rooms[index];

    public void SortByArea() => rooms.Sort();

    public int Windows => rooms.OfType<LivingRoom>().Sum(r => r.Windows);

    public int GetArea() => rooms.Sum(r => r.Area);

    public override string ToString()
    {
        var sb = new StringBuilder();

        for (int i = 0; i < rooms.Count; i++)
            sb.AppendLine($"{i}: {rooms[i]}");

        int livingArea = rooms.OfType<LivingRoom>().Sum(r => r.Area);

        sb.AppendLine($"Жилая площадь: {livingArea} м^2");
        sb.Append($"Общая площадь дома: {GetArea()} м^2");

        return sb.ToString();
    }
}
