namespace TaskNet.Shared.Kernel.Results;

public readonly record struct Error(string Code, string? Message)
{
    public static readonly Error None = new("", null);
    public static Error Validation(string message) => new("validation_error", message);
    public static Error NotFound(string entity, string? id = null)
        => new("not_found", id is null ? $"{entity} not found" : $"{entity} '{id}' not found");
    public static Error Conflict(string message) => new("conflict", message);
}
