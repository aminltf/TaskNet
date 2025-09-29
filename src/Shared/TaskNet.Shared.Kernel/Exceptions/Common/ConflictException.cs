using System.Net;
using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Common;

public sealed class ConflictException : HttpException
{
    public ConflictException(
        string message = "Conflict occurred.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null,
        Exception? inner = null)
        : base(HttpStatusCode.Conflict, ErrorCodes.Conflict, message, "Conflict", details, metadata, inner)
    { }
}
