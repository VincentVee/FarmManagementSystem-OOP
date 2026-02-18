namespace FarmManagementSystem.Models;

public class Cow : Animal
{
    public Cow(string name, decimal milkPrice, int initialFeed)
        : base(name, milkPrice, initialFeed)
    {
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Moo!");
        AddAction("MakeSound", 1);
    }

    public override string Produce()
    {
        if (!CanProduce())
            return $"{Name} must be fed before producing milk.";

        int milk = 5;

        IncreaseStock(milk);
        ResetFeedingStatus();

        return $"{Name} produced {milk} units of milk.";
    }
}
