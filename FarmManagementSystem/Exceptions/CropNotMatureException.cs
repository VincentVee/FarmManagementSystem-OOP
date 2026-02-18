namespace FarmManagementSystem.Exceptions;

public class CropNotMatureException : Exception
{
    public CropNotMatureException(string errorMessage) : base(errorMessage)
    {
        
    }
}
