using System;

class LivingRoom : Room
{
    private int windows;

    public int Windows
    {
        get => windows;
        private set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Количество окон должно быть >= 0");

            windows = value;
        }
    }

    public LivingRoom(int area, int windows) : base(area)
    {
        Windows = windows;
    }

    public override string ToString() => $"Жилая комната: {base.ToString()}, окон: {Windows}";
}
