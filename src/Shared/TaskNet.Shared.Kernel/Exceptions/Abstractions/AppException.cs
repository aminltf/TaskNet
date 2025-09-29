namespace TaskNet.Shared.Kernel.Exceptions.Abstractions;

[Serializable]
public abstract class AppException : Exception
{
    public string Code { get; }

    public string? Details { get; }

    public IReadOnlyDictionary<string, object?>? Metadata { get; }

    protected AppException(
        string code,
        string message,
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null,
        Exception? inner = null)
        : base(message, inner)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Details = details;
        Metadata = metadata;
    }
}
