using System.Net;

namespace TaskNet.Shared.Kernel.Exceptions.Abstractions;

public abstract class HttpException : AppException
{
    public HttpStatusCode StatusCode { get; }
    public string? Title { get; }

    protected HttpException(
        HttpStatusCode statusCode,
        string code,
        string message,
        string? title = null,
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null,
        Exception? inner = null)
        : base(code, message, details, metadata, inner)
    {
        StatusCode = statusCode;
        Title = title;
    }
}
