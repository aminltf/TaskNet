using TaskNet.Domain.IDs;
using TaskNet.Shared.Kernel.DDD;
using TaskStatus = TaskNet.Domain.Enums.TaskStatus;

namespace TaskNet.Domain.Events;

public sealed record TaskStatusChanged(TaskId TaskId, TaskStatus NewStatus) : DomainEvent;
