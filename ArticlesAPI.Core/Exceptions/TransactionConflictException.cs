namespace ArticlesAPI.Core.Exceptions;

public class TransactionConflictException : Exception
{
    public TransactionConflictException(string message) : base(message)
    {
    }

    public TransactionConflictException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
