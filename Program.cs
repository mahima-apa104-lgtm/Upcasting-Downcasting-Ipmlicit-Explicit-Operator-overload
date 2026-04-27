using System;

abstract class Fruit
{
    public double Price { get; set; }
    public string Sort { get; set; }

    public abstract void Taste();
}

class Apple : Fruit
{
    public double VitaminA { get; set; }
    public double VitaminB { get; set; }

    public override void Taste()
    {
        Console.WriteLine("Apple is sweet and a bit sour");
    }
}

class Pineapple : Fruit
{
    public double VitaminE { get; set; }
    public double VitaminD { get; set; }

    public override void Taste()
    {
        Console.WriteLine("Pineapple is tropical and sweet");
    }
}

class Orange : Fruit
{
    public double VitaminC { get; set; }

    public override void Taste()
    {
        Console.WriteLine("Orange is citrus and sour");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Upcasting (implicit)
        Fruit[] Basket = new Fruit[]
        {
            new Apple { Price = 2.5, Sort = "Red", VitaminA = 10, VitaminB = 5 },
            new Pineapple { Price = 4.0, Sort = "Tropical", VitaminE = 7, VitaminD = 3 },
            new Orange { Price = 3.0, Sort = "Citrus", VitaminC = 15 }
        };

        // Downcasting (explicit) + foreach
        foreach (var item in Basket)
        {
            Console.WriteLine($"Price: {item.Price}, Sort: {item.Sort}");

            if (item is Apple apple)
            {
                Console.WriteLine($"VitaminA: {apple.VitaminA}, VitaminB: {apple.VitaminB}");
            }
            else if (item is Pineapple pineapple)
            {
                Console.WriteLine($"VitaminE: {pineapple.VitaminE}, VitaminD: {pineapple.VitaminD}");
            }
            else if (item is Orange orange)
            {
                Console.WriteLine($"VitaminC: {orange.VitaminC}");
            }

            item.Taste();
            Console.WriteLine("----------------------");
        }
    }
}