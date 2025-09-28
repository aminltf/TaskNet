using TaskNet.Domain.IDs;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Domain.Events;

public sealed record ProjectRenamed(ProjectId ProjectId, string NewName) : DomainEvent;
