using System.Net;
using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Infrastructure;

public sealed class ConcurrencyException : HttpException
{
    public ConcurrencyException(
        string message = "The resource was modified by another process.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null,
        Exception? inner = null)
        : base(HttpStatusCode.PreconditionFailed, ErrorCodes.ConcurrencyConflict, message, "Concurrency Conflict", details, metadata, inner)
    { }
}
