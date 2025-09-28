using TaskNet.Domain.IDs;
using TaskNet.Domain.ValueObjects;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Domain.Events;

public sealed record ReminderScheduled(TaskId TaskId, DueDate RemindAt) : DomainEvent;
