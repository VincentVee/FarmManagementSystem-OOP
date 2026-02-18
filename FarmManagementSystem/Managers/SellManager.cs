using FarmManagementSystem.Models;
using FarmManagementSystem.Interfaces;
using FarmManagementSystem.Exceptions;

namespace FarmManagementSystem.Managers;

public static class SellManager
{
    private static readonly List<SaleTransaction> _transactions = new();
    private static decimal _totalProfit = 0;

    public static decimal TotalProfit => _totalProfit;
    public static IReadOnlyList<SaleTransaction> Transactions => _transactions.AsReadOnly();

    public static void SellFlow(Farm farm)
    {
        Console.WriteLine("\n=== Sell Menu ===");
        Console.WriteLine("1) Animal Product");
        Console.WriteLine("2) Crop");

        int choice = ReadChoice();

        if (choice == 1)
            SellFromCollection(farm.Animals.Cast<ISellable>().ToList(), farm);
        else
            SellFromCollection(farm.Crops.Cast<ISellable>().ToList(),farm);
    }

    private static void SellFromCollection(List<ISellable> items, Farm farm)
    {
        if (!items.Any())
        {
            Console.WriteLine("No items available.");
            return;
        }

        DisplayItems(items);

        int id = ReadId();

        var selectedItem = items
            .FirstOrDefault(i => (i as FarmEntity)?.Id == id);

        if (selectedItem == null)
        {
            Console.WriteLine("Item not found.");
            return;
        }

        Console.Write("Enter quantity to sell: ");
        int quantity = ReadPositiveInt();

        try
        {
            decimal revenue = selectedItem.Sell(quantity);

            farm.AddProfit(revenue);

            RecordTransaction(selectedItem, quantity, revenue,farm);

            Console.WriteLine("Item sold successfully!");
            Console.WriteLine($"Revenue: {revenue:C}");
        }
        catch (InvalidQuantityException ex)
        {
            Console.WriteLine($"Invalid quantity: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static void DisplayItems(List<ISellable> items)
    {
        foreach (var item in items)
        {
            if (item is Animal animal)
            {
                Console.WriteLine(
                    $"ID: {animal.Id} | {animal.Name} | {animal.GetType().Name} | " +
                    $"Product Price: {animal.ProductPrice:C} | Stock: {animal.ProductStock}");
            }
            else if (item is Crop crop)
            {
                Console.WriteLine(
                    $"ID: {crop.Id} | {crop.Name} | {crop.GetType().Name} | " +
                    $"Price: {crop.PriceAmount:C} | Stock: {crop.Stock}");
            }
        }
    }

    private static void RecordTransaction(
        ISellable item,
        int quantity,
        decimal revenue,Farm farm)
    {
        var entity = (FarmEntity)item;

        decimal unitPrice = revenue / quantity;

        farm.AddFarmTransaction(new SaleTransaction(
                entity.Name,
                item.GetType().Name,
                quantity,
                unitPrice));
        
    }

    private static int ReadChoice()
    {
        while (true)
        {
            Console.Write("Select option: ");
            if (int.TryParse(Console.ReadLine(), out int choice) &&
                (choice == 1 || choice == 2))
                return choice;

            Console.WriteLine("Invalid selection.");
        }
    }

    private static int ReadId()
    {
        while (true)
        {
            Console.Write("Enter ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
                return id;

            Console.WriteLine("Invalid ID.");
        }
    }

    private static int ReadPositiveInt()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;

            Console.Write("Enter a valid number greater than 0: ");
        }
    }

    public static void ReadTransactions(Farm farm)
    {
        var transactions = farm.Transactions;
        if (transactions.Count <= 0)
        {
            Console.WriteLine("There are no selling transactions yet.");
            return;
        }

        Console.WriteLine("\nFarm Selling Transactions");

        foreach (var transaction in transactions)
        {
            Console.WriteLine(
                $"Name: {transaction.ItemName} | " +
                $"Type: {transaction.ItemType} | " +
                $"Quantity: {transaction.Quantity} | " +
                $"Unit Price: {transaction.UnitPrice:C} | " +
                $"Total: {transaction.TotalPrice:C} | " +
                $"Date: {transaction.Date}");
        }

        Console.WriteLine("==============================");
        Console.WriteLine($"Total Profit: {farm.TotalProfit:C}");
        Console.WriteLine("==============================");
    }
}
