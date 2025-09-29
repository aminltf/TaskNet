using System.Net;
using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Common;

public sealed class NotFoundException : HttpException
{
    public string? Resource { get; }
    public object? Key { get; }

    public NotFoundException(
        string? resource = null,
        object? key = null,
        string message = "Resource was not found.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null)
        : base(HttpStatusCode.NotFound, ErrorCodes.NotFound, message, "Not Found", details, metadata)
    {
        Resource = resource;
        Key = key;
    }
}
