using FarmManagementSystem.Exceptions;
using FarmManagementSystem.Interfaces;

namespace FarmManagementSystem.Models;

public abstract class Crop : FarmEntity, ISellable
{
    private decimal _priceAmount;
    private int _growthTime;
    private int _requiredGrowthPeriod;
    private int _stock;

    protected int HarvestYield { get; }

    public int RequiredGrowthPeriod
    {
        get => _requiredGrowthPeriod;
        set
        {
            if (value <= 0)
                throw new InvalidQuantityException("Required growth period must be greater than 0.");
            _requiredGrowthPeriod = value;
        }
    }

    public decimal PriceAmount
    {
        get => _priceAmount;
        set
        {
            if (value <= 0)
                throw new InvalidQuantityException("Price amount must be greater than 0.");
            _priceAmount = value;
        }
    }

    public int GrowthTime => _growthTime;
    public int Stock => _stock;

    public bool IsMature => _growthTime >= _requiredGrowthPeriod;

    protected Crop(string name, decimal priceAmount, int requiredGrowthPeriod, int harvestYield)
        : base(name)
    {
        PriceAmount = priceAmount;
        RequiredGrowthPeriod = requiredGrowthPeriod;

        if (harvestYield <= 0)
            throw new InvalidQuantityException("Harvest yield must be greater than 0.");

        HarvestYield = harvestYield;

        _growthTime = 0;
        _stock = 0;
    }

    public void Grow(int days)
    {
        if (days <= 0)
            throw new InvalidQuantityException("Growth days must be greater than 0.");

        _growthTime += days;

        AddAction("Grow", days);
    }

    public void Harvest()
    {
        if (!IsMature)
            throw new CropNotMatureException(
                $"{Name} is not mature yet. {_growthTime}/{_requiredGrowthPeriod}");

        _stock += HarvestYield;
        _growthTime = 0;

        AddAction("Harvest", HarvestYield);
    }

    public decimal Sell(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidQuantityException("Sell quantity must be greater than zero.");

        if (_stock < quantity)
            throw new InvalidQuantityException("Not enough stock available to sell. Please ensure you first harvest");

        _stock -= quantity;

        AddAction("Sell", quantity);

        return quantity * PriceAmount;
    }

    public abstract override string Produce();
}
