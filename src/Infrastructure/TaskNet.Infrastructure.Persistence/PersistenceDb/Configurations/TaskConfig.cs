using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskNet.Domain.Entities;
using TaskNet.Domain.Enums;
using TaskNet.Domain.IDs;
using TaskNet.Infrastructure.Persistence.PersistenceDb.Converters;
using TaskEntity = TaskNet.Domain.Entities.Task;
using TaskStatus = TaskNet.Domain.Enums.TaskStatus;

namespace TaskNet.Infrastructure.Persistence.PersistenceDb.Configurations;

public sealed class TaskConfig : IEntityTypeConfiguration<TaskEntity>
{
    public void Configure(EntityTypeBuilder<TaskEntity> b)
    {
        b.ToTable("tasks");

        b.HasKey(t => t.Id);
        b.Property(t => t.Id)
            .HasConversion(new StronglyTypedIdConverter<TaskId>(g => new TaskId(g)))
            .ValueGeneratedNever()
            .HasColumnName("id");

        // User
        b.Property(t => t.UserId)
            .HasMaxLength(64)
            .IsRequired()
            .HasColumnName("user_id");

        // ProjectId (nullable FK)
        b.Property(t => t.ProjectId)
            .HasConversion(new StronglyTypedIdNullableConverter<ProjectId>(g => new ProjectId(g)))
 .HasColumnName("project_id");

        b.HasOne<Project>()
            .WithMany()
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.SetNull);

        // Title (Owned)
        b.OwnsOne(t => t.Title, tb =>
        {
            tb.Property(p => p.Value)
              .HasColumnName("title")
              .HasMaxLength(200)
              .IsRequired();
        });
        b.Navigation(t => t.Title).IsRequired();

        // Description
        b.Property(t => t.Description)
            .HasColumnName("description");

        // Status / Priority / Recurrence (Smart Enum -> int)
        b.Property(t => t.Status)
            .HasConversion(new EnumerationValueConverter<TaskStatus>())
            .IsRequired()
            .HasColumnName("status");

        b.Property(t => t.Priority)
            .HasConversion(new EnumerationValueConverter<TaskPriority>())
            .IsRequired()
            .HasColumnName("priority");

        b.Property(t => t.Recurrence)
            .HasConversion(new EnumerationValueConverter<RecurrenceType>())
            .IsRequired()
            .HasColumnName("recurrence");

        b.Property(t => t.StartDate).HasColumnName("start_date").HasColumnType("timestamptz");
        b.Property(t => t.CompletedAt).HasColumnName("completed_at").HasColumnType("timestamptz");
        b.Property(t => t.RecurrenceEnd).HasColumnName("recurrence_end").HasColumnType("timestamptz");

        b.OwnsOne(t => t.DueDate, db =>
        {
            db.Property(p => p.Value)
              .HasColumnName("due_date")
              .HasColumnType("timestamptz");
        });
        b.Navigation(t => t.DueDate).IsRequired(false);

        b.Property(t => t.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
        b.Property(t => t.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamptz");

        //b.HasIndex("user_id", "status", "due_date");
        //b.HasIndex("user_id", "priority");
        //b.HasIndex("project_id");

        b.Metadata.FindNavigation(nameof(TaskNet.Domain.Entities.Task.Tags))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(t => t.Tags)
         .WithMany()
         .UsingEntity<Dictionary<string, object>>(
            "task_tags",
            j => j.HasOne<Tag>()
                  .WithMany()
                  .HasForeignKey("tag_id")
                  .HasConstraintName("fk_task_tags_tag_id")
                  .OnDelete(DeleteBehavior.Cascade),
            j => j.HasOne<TaskNet.Domain.Entities.Task>()
                  .WithMany()
                  .HasForeignKey("task_id")
                  .HasConstraintName("fk_task_tags_task_id")
                  .OnDelete(DeleteBehavior.Cascade),
            j =>
            {
                j.ToTable("task_tags");
                j.HasKey("task_id", "tag_id");
                j.Property<Guid>("task_id");
                j.Property<Guid>("tag_id");
                j.HasIndex("tag_id");
            });

        // Reminders (One-to-Many)
        b.Metadata.FindNavigation(nameof(Domain.Entities.Task.Reminders))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(t => t.Reminders)
         .WithOne()
         .HasForeignKey("task_id")
         .HasConstraintName("fk_reminders_task_id")
         .OnDelete(DeleteBehavior.Cascade);
    }
}
