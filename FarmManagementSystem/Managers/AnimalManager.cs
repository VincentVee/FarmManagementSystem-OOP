using FarmManagementSystem.Exceptions;
using FarmManagementSystem.Models;

namespace FarmManagementSystem.Managers;

public static class AnimalManager
{
   
    public static void AddAnimalFlow(Farm farm)
    {
        Console.WriteLine("\n=== Add Animal ===");
        Console.WriteLine("1) Chicken");
        Console.WriteLine("2) Cow");
        Console.WriteLine("3) Sheep");

        int type = ReadAnimalType();

        Console.Write("Enter animal name: ");
        string name = ReadNonEmptyString();

        decimal productPrice = ReadProductPrice();
        int initialFeed = ReadInitialFeedLevel();

        Animal animal = CreateAnimal(type, name, productPrice, initialFeed);

        farm.AddAnimal(animal);

        Console.WriteLine(
            $"Added {animal.GetType().Name} | ID: {animal.Id} | Name: {animal.Name} | Feed: {animal.FeedLevel}");
    }

    private static Animal CreateAnimal(int type, string name, decimal price, int feed)
    {
        return type switch
        {
            1 => new Chicken(name, price, feed),
            2 => new Cow(name, price, feed),
            3 => new Sheep(name, price, feed),
            _ => throw new InvalidOperationException("Invalid animal type.")
        };
    }

    public static void FeedAnimalFlow(Farm farm)
    {
        var animals = farm.Animals;

        if (!animals.Any())
        {
            Console.WriteLine("No animals available to feed.");
            return;
        }

        Console.WriteLine("\n=== Feed Animal ===");
        DisplayAnimals(animals);

        Animal selectedAnimal = SelectAnimalById(animals);

        bool feedingSuccessful = false;

        while (!feedingSuccessful)
        {
            int feedAmount = ReadFeedAmount();

            try
            {
                selectedAnimal.Feed(feedAmount);
                Console.WriteLine($"{selectedAnimal.Name} has been fed successfully.");
                feedingSuccessful = true;
            }
            catch (InsufficientFoodException ex)
            {
                Console.WriteLine($"Not enough feed: {ex.Message}");
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            }
        }
    }

    public static void ProduceAnimalFlow(Farm farm)
    {
        var animals = farm.Animals;

        if (!animals.Any())
        {
            Console.WriteLine("No animals available.");
            return;
        }

        Console.WriteLine("\n=== Produce Animal Product ===");
        DisplayAnimals(animals);

        Animal selectedAnimal = SelectAnimalById(animals);

        Console.WriteLine(selectedAnimal.Produce());
        Console.WriteLine($"New Stock: {selectedAnimal.ProductStock}");
    }

    private static void DisplayAnimals(List<Animal> animals)
    {
        foreach (var animal in animals)
        {
            Console.WriteLine(
                $"ID: {animal.Id} | Name: {animal.Name} | Type: {animal.GetType().Name} | " +
                $"Feed: {animal.FeedLevel} | Stock: {animal.ProductStock} | Price: {animal.ProductPrice:C}");
        }
    }

    public static void ReadAnimals(Farm farm)
    {
        var animals = farm.Animals;

        Console.WriteLine("\n=== Animal Details ===");

        if (!animals.Any())
        {
            Console.WriteLine("No animals found on the farm yet.");
            return;
        }

        DisplayAnimals(animals);
        DisplayHistory(animals);
    }

    public static void DisplayHistory(List<Animal> animals)
    {
        Console.WriteLine($"Animal Action Records");
        foreach (var animal in animals)
        {
            foreach (var action in animal.GetHistory)
            {
                Console.WriteLine($"Action: {action.Action}, Quantity: {action.Quantity}, Date: {action.Date}");
            }
        }
        
       
    }

    private static Animal SelectAnimalById(List<Animal> animals)
    {
        while (true)
        {
            Console.Write("Enter Animal ID: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int id))
            {
                Console.WriteLine("Invalid ID.");
                continue;
            }

            var animal = animals.FirstOrDefault(a => a.Id == id);

            if (animal == null)
            {
                Console.WriteLine("Animal not found.");
                continue;
            }

            return animal;
        }
    }
    private static int ReadAnimalType()
    {
        while (true)
        {
            Console.Write("Select animal type (1-3): ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int type) &&
                type >= 1 && type <= 3)
                return type;

            Console.WriteLine("Invalid selection. Please enter 1, 2, or 3.");
        }
    }

    private static string ReadNonEmptyString()
    {
        while (true)
        {
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.Write("Name cannot be empty. Please enter again: ");
        }
    }

    private static decimal ReadProductPrice()
    {
        while (true)
        {
            Console.Write("Enter product price per unit: ");
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal price) && price > 0)
                return price;

            Console.WriteLine("Invalid price. Please enter a positive number.");
        }
    }

    private static int ReadInitialFeedLevel()
    {
        while (true)
        {
            Console.Write("Enter initial feed level: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int feed) && feed >= 0)
                return feed;

            Console.WriteLine("Invalid feed level. Enter 0 or greater.");
        }
    }

    private static int ReadFeedAmount()
    {
        while (true)
        {
            Console.Write("Enter feed amount: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int amount) && amount > 0)
                return amount;

            Console.WriteLine("Invalid amount. Please enter a positive number.");
        }
    }
}
