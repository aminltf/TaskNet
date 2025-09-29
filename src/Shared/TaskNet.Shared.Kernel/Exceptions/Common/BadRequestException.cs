using System.Net;
using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Common;

public sealed class BadRequestException : HttpException
{
    public BadRequestException(
        string message = "The request is invalid.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null,
        Exception? inner = null)
        : base(HttpStatusCode.BadRequest, ErrorCodes.BadRequest, message, "Bad Request", details, metadata, inner)
    { }
}
