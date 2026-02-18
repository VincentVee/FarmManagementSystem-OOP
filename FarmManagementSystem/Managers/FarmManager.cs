namespace FarmManagementSystem.Managers;

using FarmManagementSystem.Models;

public class FarmManager
{
    private readonly List<Farm> _farms = new();

    public void AddFarm(Farm farm)
    {
        _farms.Add(farm);
    }

    public IReadOnlyList<Farm> GetFarms()
    {
        return _farms;
    }

    public Farm? GetFarmById(int id)
    {
        return _farms.FirstOrDefault(f => f.Id == id);
    }
}
