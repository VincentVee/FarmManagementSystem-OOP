using System;
using System.Collections.Generic;
using System.Text;

namespace FarmManagementSystem.Interfaces;

public interface ISellable
{
    public decimal Sell(int quantity);
}
