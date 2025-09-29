using System.Net;
using TaskNet.Shared.Kernel.Exceptions.Abstractions;

namespace TaskNet.Shared.Kernel.Exceptions.Common;

public sealed class ValidationException : HttpException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationException(
        IReadOnlyDictionary<string, string[]> errors,
        string message = "One or more validation errors occurred.",
        string? details = null,
        IReadOnlyDictionary<string, object?>? metadata = null)
        : base(HttpStatusCode.UnprocessableEntity, ErrorCodes.ValidationFailed, message, "Validation Failed", details, metadata)
    {
        Errors = errors;
    }
}
