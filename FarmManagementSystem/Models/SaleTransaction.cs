namespace FarmManagementSystem.Models;

public class SaleTransaction
{
    public string ItemName { get; }
    public string ItemType { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public decimal TotalPrice { get; }
    public DateTime Date { get; }

    public SaleTransaction(string itemName, string itemType, int quantity, decimal unitPrice)
    {
        ItemName = itemName;
        ItemType = itemType;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TotalPrice = quantity * unitPrice;
        Date = DateTime.Now;
    }
}
