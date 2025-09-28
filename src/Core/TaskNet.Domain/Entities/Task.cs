using TaskNet.Domain.Enums;
using TaskNet.Domain.IDs;
using TaskNet.Domain.ValueObjects;
using TaskNet.Domain.Events;
using TaskNet.Shared.Kernel.DDD;
using TaskNet.Shared.Kernel.Time;
using TaskStatus = TaskNet.Domain.Enums.TaskStatus;

namespace TaskNet.Domain.Entities;

public sealed class Task : AggregateRoot<TaskId>
{
    private readonly List<Tag> _tags = new();
    private readonly List<Reminder> _reminders = new();

    public string UserId { get; private set; } = default!;
    public ProjectId? ProjectId { get; private set; }

    public TaskTitle Title { get; private set; } = default!;
    public string? Description { get; private set; }

    public TaskStatus Status { get; private set; } = TaskStatus.Todo;
    public TaskPriority Priority { get; private set; } = TaskPriority.Normal;

    public DateTimeOffset? StartDate { get; private set; }
    public DueDate? DueDate { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public RecurrenceType Recurrence { get; private set; } = RecurrenceType.None;
    public DateTimeOffset? RecurrenceEnd { get; private set; }

    public IReadOnlyCollection<Tag> Tags => _tags.AsReadOnly();
    public IReadOnlyCollection<Reminder> Reminders => _reminders.AsReadOnly();

    private Task() { } // for EF

    private Task(TaskId id, string userId, TaskTitle title, TaskPriority priority, IClock clock)
    {
        Id = id;
        UserId = userId;
        Title = title;
        Priority = priority;
        CreatedAt = clock.UtcNow;
        UpdatedAt = clock.UtcNow;

        Raise(new TaskCreated(Id, Title.Value));
    }

    public static Task Create(string userId, string title, TaskPriority? priority, IClock clock)
    {
        var task = new Task(TaskId.New(), userId, TaskTitle.Create(title), priority ?? TaskPriority.Normal, clock);
        return task;
    }

    public void ChangeStatus(TaskStatus newStatus, IClock clock)
    {
        if (Status == newStatus) return;
        Status = newStatus;
        UpdatedAt = clock.UtcNow;
        if (newStatus == TaskStatus.Done)
            CompletedAt = clock.UtcNow;

        Raise(new TaskStatusChanged(Id, newStatus));
    }

    public void SetDueDate(DueDate dueDate, IClock clock)
    {
        DueDate = dueDate;
        UpdatedAt = clock.UtcNow;
    }

    public void AddReminder(DueDate remindAt, IClock clock)
    {
        var reminder = new Reminder(remindAt.Value);
        _reminders.Add(reminder);
        UpdatedAt = clock.UtcNow;

        Raise(new ReminderScheduled(Id, remindAt));
    }

    public void AddTag(Tag tag)
    {
        if (_tags.Any(t => t.Id == tag.Id)) return;
        _tags.Add(tag);
    }
}
