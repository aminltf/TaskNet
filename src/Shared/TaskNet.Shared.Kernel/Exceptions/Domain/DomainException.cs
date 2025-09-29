using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Domain;

public class DomainException : AppException
{
    public DomainException(
        string code = ErrorCodes.DomainRuleViolated,
        string message = "Domain rule violated.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null,
        Exception? inner = null)
        : base(code, message, details, metadata, inner)
    { }
}
