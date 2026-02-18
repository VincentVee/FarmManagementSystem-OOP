namespace FarmManagementSystem.Models;

public class Chicken : Animal
{
    public Chicken(string name, decimal eggPrice, int initialFeed)
        : base(name, eggPrice, initialFeed)
    {
    }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Cluck!");
        AddAction("MakeSound", 1);
    }

    public override string Produce()
    {
        if (!CanProduce())
            return $"{Name} must be fed before laying eggs.";

        int eggs = 2;

        IncreaseStock(eggs);
        ResetFeedingStatus();

        return $"{Name} produced {eggs} eggs.";
    }
}
