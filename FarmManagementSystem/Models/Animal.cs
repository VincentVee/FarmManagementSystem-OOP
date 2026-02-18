using FarmManagementSystem.Exceptions;
using FarmManagementSystem.Interfaces;

namespace FarmManagementSystem.Models;

public abstract class Animal : FarmEntity, ISellable
{
    private int _feedLevel;
    private int _productStock;
    private decimal _productPrice;
    private bool _hasBeenFed;

    public int FeedLevel => _feedLevel;
    public int ProductStock => _productStock;

    public decimal ProductPrice
    {
        get => _productPrice;
        set
        {
            if (value <= 0)
                throw new InvalidQuantityException("Product price must be greater than zero.");

            _productPrice = value;
        }
    }

    protected Animal(string name, decimal productPrice, int initialFeed)
        : base(name)
    {
        if (initialFeed < 0)
            throw new InvalidQuantityException("Initial feed cannot be negative.");

        _feedLevel = initialFeed;
        ProductPrice = productPrice;
        _productStock = 0;
        _hasBeenFed = false;
    }

    public void Feed(int amount)
    {
        if (amount <= 0)
            throw new InvalidQuantityException("Feed amount must be greater than zero.");

        if (_feedLevel < amount)
            throw new InsufficientFoodException(
                $"Not enough feed available. Current feed: {_feedLevel}");

        _feedLevel -= amount;
        _hasBeenFed = true;

        AddAction("Feed", amount);
    }

    protected bool CanProduce() => _hasBeenFed;

    protected void IncreaseStock(int quantity)
    {
        _productStock += quantity;
        AddAction("Produce", quantity);
    }

    protected void ResetFeedingStatus()
    {
        _hasBeenFed = false;
    }
    public decimal Sell(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidQuantityException("Sell quantity must be greater than zero.");

        if (_productStock < quantity)
            throw new InvalidQuantityException("Not enough product stock available.");

        _productStock -= quantity;
        AddAction("Sell", quantity);

        return quantity * ProductPrice;
    }

    public abstract void MakeSound();
}
