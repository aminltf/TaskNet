using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskNet.Domain.Entities;

namespace TaskNet.Infrastructure.Persistence.PersistenceDb.Configurations;

public sealed class ReminderConfig : IEntityTypeConfiguration<Reminder>
{
    public void Configure(EntityTypeBuilder<Reminder> b)
    {
        b.ToTable("reminders");

        b.HasKey(r => r.Id);
        b.Property(r => r.Id)
            .ValueGeneratedNever()
            .HasColumnName("id");

        b.Property<Guid>("task_id").HasColumnName("task_id");

        b.OwnsOne(r => r.RemindAt, rb =>
        {
            rb.Property(p => p.Value)
              .HasColumnName("remind_at")
              .HasColumnType("timestamptz")
              .IsRequired();
        });

        b.Property(r => r.SentAt)
            .HasColumnName("sent_at")
            .HasColumnType("timestamptz");
    }
}
