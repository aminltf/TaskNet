using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Domain.IDs;

public sealed record TagId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static TagId New() => new(Guid.NewGuid());
}
