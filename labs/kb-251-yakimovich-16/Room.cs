using System;

abstract class Room : IComparable<Room>
{
    private int area;

    public int Area
    {
        get => area;
        private set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Площадь должна быть > 0");

            area = value;
        }
    }

    protected Room(int area)
    {
        Area = area;
    }

    public int CompareTo(Room? other)
    {
        if (other is null) return 1;
        return Area.CompareTo(other.Area);
    }

    public override string ToString() => $"площадь {Area} м^2";
}
