namespace FarmManagementSystem.Exceptions;

public class InsufficientFoodException : Exception
{
    public InsufficientFoodException(string errorMessage) : base(errorMessage)
    {
            
    }

}
