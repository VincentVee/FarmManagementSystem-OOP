namespace FarmManagementSystem.Models;

public class Wheat : Crop
{
    public Wheat(string name, decimal price, int requiredGrowthPeriod) : base(name, price,requiredGrowthPeriod,harvestYield: 1)
    {
    }
    public override string Produce()
    {
        return $"{Name} produces grains.";
    }

}

