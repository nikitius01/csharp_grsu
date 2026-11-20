using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var house = new House();

        house.Add(new LivingRoom(20, 2));
        house.Add(new TechRoom(18, "гараж"));

        house.Add(new LivingRoom(12, 1));
        house.Add(new TechRoom(6, "кладовка"));

        house.Add(new LivingRoom(15, 0));
        house.Add(new TechRoom(9, "котельная"));

        house.SortByArea();

        bool hasWindows = house[0] is LivingRoom lr && lr.Windows > 0;

        Console.WriteLine($"Окна в помещении с индексом 0: {(hasWindows ? "есть" : "нет")}");
        Console.WriteLine($"Всего окон в доме: {house.Windows}");

        Console.WriteLine();
    
        Console.WriteLine(house);
    }
}
