using TaskNet.Domain.ValueObjects;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Domain.Entities;

public sealed class Reminder : Entity<Guid>
{
    public DueDate RemindAt { get; private set; } = default!;
    public DateTimeOffset? SentAt { get; private set; }

    private Reminder() { } // EF

    internal Reminder(DateTimeOffset remindAt)
    {
        Id = Guid.NewGuid();
        RemindAt = DueDate.From(remindAt);
    }

    public void MarkSent(DateTimeOffset at) => SentAt = at;
}
