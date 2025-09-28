using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskNet.Domain.Entities;
using TaskNet.Domain.Enums;
using TaskNet.Domain.IDs;
using TaskNet.Infrastructure.Persistence.PersistenceDb.Converters;

namespace TaskNet.Infrastructure.Persistence.PersistenceDb.Configurations;

public sealed class ProjectConfig : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> b)
    {
        b.ToTable("projects");

        b.HasKey(p => p.Id);
        b.Property(p => p.Id)
            .HasConversion(new StronglyTypedIdConverter<ProjectId>(g => new ProjectId(g)))
            .ValueGeneratedNever()
            .HasColumnName("id");

        b.Property(p => p.UserId)
            .HasMaxLength(64)
            .IsRequired()
            .HasColumnName("user_id");

        b.OwnsOne(p => p.Name, nb =>
        {
            nb.Property(n => n.Value)
              .HasColumnName("name")
              .HasMaxLength(100)
              .IsRequired();
        });
        b.Navigation(p => p.Name).IsRequired();

        b.OwnsOne(p => p.Color, cb =>
        {
            cb.Property(c => c.Value)
              .HasColumnName("color")
              .HasMaxLength(7);
        });

        b.Property(p => p.Status)
            .HasConversion(new EnumerationValueConverter<ProjectStatus>())
            .IsRequired()
            .HasColumnName("status");

        b.Property(p => p.OrderIndex)
            .HasColumnName("order_index");

        b.Property(p => p.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
        b.Property(p => p.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamptz");

        //b.HasIndex("user_id", "name").IsUnique();
    }
}
