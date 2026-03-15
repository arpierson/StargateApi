namespace StargateAPI.CustomExceptions;

public class PersonNotFoundException(string message) : Exception(message)
{
}