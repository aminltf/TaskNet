using TaskNet.Domain.IDs;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Domain.Entities;

public sealed class Tag : Entity<TagId>
{
    public string UserId { get; private set; } = default!;
    public string Name { get; private set; } = default!;

    private Tag() { }

    private Tag(TagId id, string userId, string name)
    {
        Id = id;
        UserId = userId;
        Name = name;
    }

    public static Tag Create(string userId, string name)
        => new(TagId.New(), userId, name);
}
