using System;

class Program
{
    static void Main()
    {
        const double pricePerSmall = 25;
        const double pricePerLarge = 35;
        const double taxRate = 0.06;

        Console.Write("Number of small carpets: ");
        int smallCarpets = int.Parse(Console.ReadLine());

        Console.Write("Number of large carpets: ");
        int largeCarpets = int.Parse(Console.ReadLine());

        double cost = (smallCarpets * pricePerSmall) + (largeCarpets * pricePerLarge);
        double tax = cost * taxRate;
        double total = cost + tax;

        Console.WriteLine("\nEstimate for carpet cleaning service");
        Console.WriteLine($"Number of small carpets: {smallCarpets}");
        Console.WriteLine($"Number of large carpets: {largeCarpets}");
        Console.WriteLine($"Price per small room: ${pricePerSmall}");
        Console.WriteLine($"Price per large room: ${pricePerLarge}");
        Console.WriteLine($"Cost: ${cost}");
        Console.WriteLine($"Tax: ${tax}");
        Console.WriteLine("==========================");
        Console.WriteLine($"Total estimate: ${total}");
        Console.WriteLine("This estimate is valid for 30 days");
    }
}