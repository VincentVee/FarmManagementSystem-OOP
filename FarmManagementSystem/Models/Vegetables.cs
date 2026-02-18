namespace FarmManagementSystem.Models;

public class Vegetables : Crop
{
    public Vegetables(string name, decimal priceAmount, int requiredGrowthPeriod) 
        : base(name, priceAmount, requiredGrowthPeriod,harvestYield: 1)
    {
    }
    public override string Produce()
    {
        return $"{Name} produces vegetables.";
    }
}
