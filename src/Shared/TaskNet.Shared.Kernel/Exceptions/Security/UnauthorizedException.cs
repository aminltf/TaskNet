using System.Net;
using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Security;

public sealed class UnauthorizedException : HttpException
{
    public UnauthorizedException(
        string message = "Authentication is required.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null)
        : base(HttpStatusCode.Unauthorized, ErrorCodes.Unauthorized, message, "Unauthorized", details, metadata)
    { }
}
