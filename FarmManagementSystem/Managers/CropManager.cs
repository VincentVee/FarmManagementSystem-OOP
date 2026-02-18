using FarmManagementSystem.Exceptions;
using FarmManagementSystem.Models;

namespace FarmManagementSystem.Managers;

public static class CropManager
{
   
    public static void AddCropFlow(Farm farm)
    {
        Console.WriteLine("\n=== Add Crop ===");
        Console.WriteLine("1) Wheat");
        Console.WriteLine("2) Corn");
        Console.WriteLine("3) Vegetables");

        int type = ReadCropType();

        Console.Write("Enter crop name: ");
        string name = ReadNonEmptyString();

        int growthPeriod = ReadRequiredGrowthPeriod();
        decimal price = ReadPrice();

        Crop crop = CreateCrop(type, name, price, growthPeriod);

        farm.AddCrop(crop);

        Console.WriteLine(
            $"Added {crop.GetType().Name} | ID: {crop.Id} | Name: {crop.Name}");
    }

    private static Crop CreateCrop(int type, string name, decimal price, int growthPeriod)
    {
        return type switch
        {
            1 => new Wheat(name, price, growthPeriod),
            2 => new Corn(name, price, growthPeriod),
            3 => new Vegetables(name, price, growthPeriod),
            _ => throw new InvalidOperationException("Invalid crop type.")
        };
    }

    public static void GrowCropFlow(Farm farm)
    {
        var crops = farm.Crops;

        if (!crops.Any())
        {
            Console.WriteLine("No crops available to grow.");
            return;
        }

        Console.WriteLine("\n=== Grow Crop ===");
        DisplayCrops(crops);

        Crop crop = SelectCropById(crops);

        Console.Write("Enter number of days to grow: ");
        int days = ReadPositiveInt();

        try
        {
            crop.Grow(days);

            Console.WriteLine(
                $"{crop.Name} grew for {days} day(s). " +
                $"Progress: {crop.GrowthTime}/{crop.RequiredGrowthPeriod}");

            if (crop.IsMature)
                Console.WriteLine("Crop is now mature and ready for harvest.");
        }
        catch (InvalidQuantityException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public static void HarvestCropFlow(Farm farm)
    {
        var crops = farm.Crops;

        if (!crops.Any())
        {
            Console.WriteLine("No crops available to harvest.");
            return;
        }

        Console.WriteLine("\n=== Harvest Crop ===");
        DisplayCrops(crops);

        Crop crop = SelectCropById(crops);

        try
        {
            crop.Harvest();

            Console.WriteLine(
                $"{crop.Name} harvested successfully. " +
                $"Stock: {crop.Stock}");
        }
        catch (CropNotMatureException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static void DisplayCrops(IEnumerable<Crop> crops)
    {
        foreach (var crop in crops)
        {
            Console.WriteLine(
                $"ID: {crop.Id} | " +
                $"Name: {crop.Name} | " +
                $"Type: {crop.GetType().Name} | " +
                $"Stock: {crop.Stock} | " +
                $"Growth: {crop.GrowthTime}/{crop.RequiredGrowthPeriod}");
        }
    }

    public static void DisplayHistory(List<Crop> crops)
    {
        Console.WriteLine($"Crop Action Records");
        foreach (var crop in crops)
        {
            foreach (var action in crop.GetHistory)
            {
                Console.WriteLine($"Action: {action.Action}, Quantity: {action.Quantity}, Date: {action.Date}");
            }
        }


    }

    public static void ReadCrops(Farm farm)
    {
        var crops = farm.Crops;

        Console.WriteLine("\n=== Crop Report ===");

        if (!crops.Any())
        {
            Console.WriteLine("No crops available.");
            return;
        }

        DisplayCrops(crops);
        DisplayHistory(crops);
    }

    private static Crop SelectCropById(List<Crop> crops)
    {
        while (true)
        {
            Console.Write("Enter Crop ID: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int id))
            {
                Console.WriteLine("Invalid ID.");
                continue;
            }

            var crop = crops.FirstOrDefault(c => c.Id == id);

            if (crop == null)
            {
                Console.WriteLine("Crop not found.");
                continue;
            }

            return crop;
        }
    }
    private static int ReadCropType()
    {
        while (true)
        {
            Console.Write("Select crop type (1–3): ");
            if (int.TryParse(Console.ReadLine(), out int type) &&
                type is >= 1 and <= 3)
                return type;

            Console.WriteLine("Invalid selection.");
        }
    }

    private static string ReadNonEmptyString()
    {
        while (true)
        {
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.Write("Name cannot be empty. Try again: ");
        }
    }

    private static decimal ReadPrice()
    {
        while (true)
        {
            Console.Write("Enter price per unit: ");

            if (decimal.TryParse(Console.ReadLine(), out decimal price) &&
                price > 0)
                return price;

            Console.WriteLine("Invalid price. Enter a positive number.");
        }
    }

    private static int ReadRequiredGrowthPeriod()
    {
        while (true)
        {
            Console.Write("Enter required growth period (days): ");

            if (int.TryParse(Console.ReadLine(), out int days) &&
                days > 0)
                return days;

            Console.WriteLine("Invalid number. Must be greater than 0.");
        }
    }

    private static int ReadPositiveInt()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int value) &&
                value > 0)
                return value;

            Console.Write("Enter a valid number greater than 0: ");
        }
    }
}
