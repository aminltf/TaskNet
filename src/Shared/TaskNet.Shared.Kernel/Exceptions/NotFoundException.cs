namespace TaskNet.Shared.Kernel.Exceptions;

public class NotFoundException : DomainException
{
    public NotFoundException(string entity, string? id = null)
        : base(id is null ? $"{entity} not found" : $"{entity} '{id}' not found") { }
}
