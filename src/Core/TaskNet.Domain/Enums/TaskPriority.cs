using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Domain.Enums;

public sealed class TaskPriority : Enumeration
{
    public static readonly TaskPriority Low = new(1, nameof(Low));
    public static readonly TaskPriority Normal = new(2, nameof(Normal));
    public static readonly TaskPriority High = new(3, nameof(High));

    private TaskPriority(int value, string name) : base(value, name) { }
}
