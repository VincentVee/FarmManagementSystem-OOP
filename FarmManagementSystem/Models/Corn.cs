using System;
using System.Collections.Generic;
using System.Text;

namespace FarmManagementSystem.Models;

public class Corn : Crop
{
    public Corn(string name, decimal priceAmount, int requiredGrowthPeriod) : base(name, priceAmount, requiredGrowthPeriod, harvestYield: 1)
    {

    }
public override string Produce()
{
        return $"{Name} produces corncobs.";
}

}