namespace TaskNet.Shared.Kernel.Exceptions;

public class ConcurrencyException : DomainException
{
    public ConcurrencyException(string message) : base(message) { }
}
