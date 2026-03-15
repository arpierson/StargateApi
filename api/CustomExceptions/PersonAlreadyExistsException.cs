namespace StargateAPI.CustomExceptions;

public class PersonAlreadyExistsException(string message) : Exception(message)
{
}