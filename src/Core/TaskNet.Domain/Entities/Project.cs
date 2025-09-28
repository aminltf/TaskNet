using TaskNet.Domain.Enums;
using TaskNet.Domain.Events;
using TaskNet.Domain.IDs;
using TaskNet.Domain.ValueObjects;
using TaskNet.Shared.Kernel.DDD;
using TaskNet.Shared.Kernel.Time;

namespace TaskNet.Domain.Entities;

public sealed class Project : AggregateRoot<ProjectId>
{
    public string UserId { get; private set; } = default!;
    public ProjectName Name { get; private set; } = default!;
    public ProjectColor? Color { get; private set; }
    public ProjectStatus Status { get; private set; } = ProjectStatus.Active;
    public int? OrderIndex { get; private set; }

    private Project() { } // EF

    private Project(ProjectId id, string userId, ProjectName name, ProjectColor? color, IClock clock)
    {
        Id = id;
        UserId = userId;
        Name = name;
        Color = color;
        CreatedAt = clock.UtcNow;
        UpdatedAt = clock.UtcNow;

        Raise(new ProjectCreated(Id, Name.Value));
    }

    public static Project Create(string userId, string name, IClock clock, string? colorHex = null, int? orderIndex = null)
    {
        var project = new Project(ProjectId.New(), userId, ProjectName.Create(name),
            colorHex is null ? null : ProjectColor.From(colorHex), clock);
        project.OrderIndex = orderIndex;
        return project;
    }

    public void Rename(string newName, IClock clock)
    {
        var pn = ProjectName.Create(newName);
        if (pn.Value.Equals(Name.Value, StringComparison.OrdinalIgnoreCase))
            return;
        Name = pn;
        UpdatedAt = clock.UtcNow;
        Raise(new ProjectRenamed(Id, Name.Value));
    }

    public void SetColor(string? colorHex, IClock clock)
    {
        Color = string.IsNullOrWhiteSpace(colorHex) ? null : ProjectColor.From(colorHex);
        UpdatedAt = clock.UtcNow;
    }

    public void Archive(IClock clock)
    {
        if (Status == ProjectStatus.Archived) return;
        Status = ProjectStatus.Archived;
        UpdatedAt = clock.UtcNow;
        Raise(new ProjectArchived(Id));
    }

    public void Unarchive(IClock clock)
    {
        if (Status == ProjectStatus.Active) return;
        Status = ProjectStatus.Active;
        UpdatedAt = clock.UtcNow;
        Raise(new ProjectUnarchived(Id));
    }

    public void SetOrder(int? index, IClock clock)
    {
        OrderIndex = index;
        UpdatedAt = clock.UtcNow;
    }
}
