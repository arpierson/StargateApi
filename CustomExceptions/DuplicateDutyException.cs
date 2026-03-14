namespace StargateAPI.CustomExceptions;

public class DuplicateDutyException(string message) : Exception(message)
{
}