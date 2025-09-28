using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Domain.Enums;

public sealed class TaskStatus : Enumeration
{
    public static readonly TaskStatus Todo = new(1, nameof(Todo));
    public static readonly TaskStatus InProgress = new(2, nameof(InProgress));
    public static readonly TaskStatus Done = new(3, nameof(Done));

    private TaskStatus(int value, string name) : base(value, name) { }
}
