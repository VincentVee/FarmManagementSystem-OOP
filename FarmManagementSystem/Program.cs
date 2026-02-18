using FarmManagementSystem.Exceptions;
using FarmManagementSystem.Managers;
using FarmManagementSystem.Models;

FarmManager farmManager = new();
Farm? currentFarm = null;

// ============================================
// FARM NAME VALIDATION METHOD
// ============================================

string ReadValidFarmName()
{
    while (true)
    {
        Console.Write("Enter farm name: ");
        string? name = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(name))
            return name.Trim();

        Console.WriteLine("Farm name cannot be empty.");
    }
}

// ============================================
// MAIN LOOP
// ============================================

while (true)
{
    try
    {
        //farm selection
        if (currentFarm == null)
        {
            // No farms exist yet
            if (!farmManager.GetFarms().Any())
            {
                Console.WriteLine("\nNo farms available.");
                Console.WriteLine("1) Create New Farm");
                Console.WriteLine("0) Exit");

                string? input = Console.ReadLine();

                if (input == "1")
                {
                    string name = ReadValidFarmName();

                    currentFarm = new Farm(name);
                    farmManager.AddFarm(currentFarm);

                    Console.WriteLine($"Farm '{name}' created successfully.");
                }
                else if (input == "0")
                {
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid selection.");
                }

                continue;
            }
            else
            {
                Console.WriteLine("\n=== Select Farm ===");

                foreach (var farm in farmManager.GetFarms())
                {
                    Console.WriteLine($"ID: {farm.Id} | Name: {farm.Name}");
                }

                Console.WriteLine("C) Create New Farm");
                Console.WriteLine("0) Exit");

                string? input = Console.ReadLine();

                if (input == "0")
                    return;

                if (input?.ToUpper() == "C")
                {
                    string name = ReadValidFarmName();

                    currentFarm = new Farm(name);
                    farmManager.AddFarm(currentFarm);

                    Console.WriteLine($"Farm '{name}' created successfully.");
                }
                else if (int.TryParse(input, out int farmId))
                {
                    currentFarm = farmManager.GetFarmById(farmId);

                    if (currentFarm == null)
                        Console.WriteLine("Farm not found.");
                }
                else
                {
                    Console.WriteLine("Invalid selection.");
                }

                continue;
            }
        }

        //main menu
        Console.WriteLine($"\n=== FARM: {currentFarm.Name} ===");
        Console.WriteLine("1) Add Animal");
        Console.WriteLine("2) Add Crop");
        Console.WriteLine("3) Feed Animal");
        Console.WriteLine("4) Produce Animal Product");
        Console.WriteLine("5) Grow Crop");
        Console.WriteLine("6) Harvest Crop");
        Console.WriteLine("7) Sell Product");
        Console.WriteLine("8) Simulate Day");
        Console.WriteLine("9) Farm Report");
        Console.WriteLine("S) Switch Farm");
        Console.WriteLine("0) Exit");

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                AnimalManager.AddAnimalFlow(currentFarm);
                break;

            case "2":
                CropManager.AddCropFlow(currentFarm);
                break;

            case "3":
                AnimalManager.FeedAnimalFlow(currentFarm);
                break;

            case "4":
                AnimalManager.ProduceAnimalFlow(currentFarm);
                break;

            case "5":
                CropManager.GrowCropFlow(currentFarm);
                break;

            case "6":
                CropManager.HarvestCropFlow(currentFarm);
                break;

            case "7":
                SellManager.SellFlow(currentFarm);
                break;

            case "8":
                currentFarm.SimulateDay();
                Console.WriteLine("One day has passed on the farm.");
                break;

            case "9":
                AnimalManager.ReadAnimals(currentFarm);
                CropManager.ReadCrops(currentFarm);
                SellManager.ReadTransactions(currentFarm);
                break;

            case "S":
            case "s":
                currentFarm = null; // force reselection
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid selection.");
                break;
        }
    }
    catch (InvalidQuantityException ex)
    {
        Console.WriteLine($"Invalid input: {ex.Message}");
    }
    catch (CropNotMatureException ex)
    {
        Console.WriteLine($"Cannot harvest: {ex.Message}");
    }
    catch (InsufficientFoodException ex)
    {
        Console.WriteLine($"Not enough feed: {ex.Message}");
    }
}
