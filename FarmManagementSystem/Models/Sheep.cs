namespace FarmManagementSystem.Models;

public class Sheep : Animal
{
    public Sheep(string name, decimal woolPrice, int initialFeed)
        : base(name, woolPrice, initialFeed)
    {
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Baa!");
        AddAction("MakeSound", 1);
    }

    public override string Produce()
    {
        if (!CanProduce())
            return $"{Name} must be fed before producing wool.";

        int wool = 3;

        IncreaseStock(wool);
        ResetFeedingStatus();

        return $"{Name} produced {wool} units of wool.";
    }
}
