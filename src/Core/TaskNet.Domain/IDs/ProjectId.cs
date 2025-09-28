using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Domain.IDs;

public sealed record ProjectId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static ProjectId New() => new(Guid.NewGuid());
}
