namespace FarmManagementSystem.Models;

public class Farm
{
    private static int _idCounter;

    private readonly List<Animal> _animals = new();
    private readonly List<Crop> _crops = new();
    private List<SaleTransaction> _transactions = new();

    private decimal _totalProfit;

    public int Id { get; }
    public string Name { get; }

    public Farm(string name)
    {
        Id = ++_idCounter;
        Name = name;
    }

    public List<Animal> Animals => _animals;
    public List<Crop> Crops => _crops;
    public List<SaleTransaction> Transactions => _transactions;

    public decimal TotalProfit => _totalProfit;

    public void AddAnimal(Animal animal) => _animals.Add(animal);
    public void AddCrop(Crop crop) => _crops.Add(crop);
    public void AddFarmTransaction(SaleTransaction transaction) => _transactions.Add(transaction);

    public void AddProfit(decimal amount)
    {
        _totalProfit += amount;
    }

    public void SimulateDay()
    {
        foreach (var crop in _crops)
            crop.Grow(1);

        foreach (var animal in _animals)
        {
            // Optional automatic feeding rule
            if (animal.FeedLevel > 0)
            {
                try
                {
                    animal.Feed(1);
                }
                catch
                {
                    // ignore if cannot feed
                }
            }
        }
    }
}
