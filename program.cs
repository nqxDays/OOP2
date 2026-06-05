using System;

class Freezer
{
    private string brand;
    private int volume;
    private double temperature;
    private bool isOn;
    private decimal price;

    public Freezer()
        : this("Unknown", 100, -18, false, 10000)
    {
    }

    public Freezer(string brand, int volume)
        : this(brand, volume, -18, false, 10000)
    {
    }

    public Freezer(string brand, int volume, double temperature, bool isOn, decimal price)
    {
        this.brand = brand;
        this.volume = volume;
        this.temperature = temperature;
        this.isOn = isOn;
        this.price = price;
    }

    public override string ToString()
    {
        return $"Марка: {brand}, Об'єм: {volume} л, Температура: {temperature}°C, Стан: {(isOn ? "Увімкнена" : "Вимкнена")}, Ціна: {price} грн";
    }
}

class Program
{
    static void Main()
    {
        Freezer[] freezers =
        {
            new Freezer(),
            new Freezer("Samsung", 200),
            new Freezer("LG", 180, -20, true, 15000),
            new Freezer("Bosch", 250, -22, true, 18000),
            new Freezer("Whirlpool", 220, -19, false, 16000)
        };

        foreach (Freezer freezer in freezers)
        {
            Console.WriteLine(freezer);
        }
    }
}