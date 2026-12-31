namespace backend.Services;

public class BusinessRuleException(string message, int status = 400) : Exception(message)
{
    public int Status { get; } = status;
}
