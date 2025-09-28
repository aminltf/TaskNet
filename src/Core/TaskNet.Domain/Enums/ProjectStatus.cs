using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Domain.Enums;

public sealed class ProjectStatus : Enumeration
{
    public static readonly ProjectStatus Active = new(1, nameof(Active));
    public static readonly ProjectStatus Archived = new(2, nameof(Archived));

    private ProjectStatus(int value, string name) : base(value, name) { }
}
