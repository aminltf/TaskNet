using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Domain.IDs;

public sealed record TaskId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static TaskId New() => new(Guid.NewGuid());
}
