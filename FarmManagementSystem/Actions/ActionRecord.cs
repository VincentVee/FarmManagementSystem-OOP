namespace FarmManagementSystem.Actions;

public class ActionRecord
{
    public string Action { get; }
    public int Quantity { get; }
    public DateTime Date { get; }

    public ActionRecord(string actionType, int quantity)
    {
        Action = actionType;
        Quantity = quantity;
        Date = DateTime.Now;
    }

}
