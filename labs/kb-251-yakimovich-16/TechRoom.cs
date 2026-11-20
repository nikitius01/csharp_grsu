using System;

class TechRoom : Room
{
    private string purpose = "";

    public string Purpose
    {
        get => purpose;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Назначение не может быть пустым", nameof(value));
        
            purpose = value;
        }
    }

    public TechRoom(int area, string purpose) : base(area)
    {
        Purpose = purpose;
    }

    public override string ToString() => $"Тех. помещение ({Purpose}): {base.ToString()}";
}
