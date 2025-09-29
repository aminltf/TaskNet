using System.Net;
using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Infrastructure;

public sealed class ExternalServiceException : HttpException
{
    public string? ServiceName { get; }
    public int? UpstreamStatusCode { get; }

    public ExternalServiceException(
        string? serviceName = null,
        int? upstreamStatusCode = null,
        string message = "External service failed.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null,
        Exception? inner = null)
        : base(HttpStatusCode.BadGateway, ErrorCodes.UpstreamFailed, message, "Upstream Failure", details, metadata, inner)
    {
        ServiceName = serviceName;
        UpstreamStatusCode = upstreamStatusCode;
    }
}
