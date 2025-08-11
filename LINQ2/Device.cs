using System;

internal class Device
{
    public string Name { get; }
    public string Manufacturer { get; }
    public decimal Price { get; }

    public Device(string name, string manufacturer, decimal price)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
    }

    public override string ToString()
    {
        return $"{Name} ({Manufacturer}), Price: {Price:C}";
    }
}
