namespace FarmManagementSystem.Exceptions;

public class InvalidQuantityException : Exception
{
    public InvalidQuantityException(string errorMessage) : base(errorMessage)
    {
        
    }
}
