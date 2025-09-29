using System.Net;
using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Security;

public sealed class ForbiddenException : HttpException
{
    public ForbiddenException(
        string message = "You do not have permission to perform this action.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null)
        : base(HttpStatusCode.Forbidden, ErrorCodes.Forbidden, message, "Forbidden", details, metadata)
    { }
}
