using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskNet.Domain.Entities;
using TaskNet.Domain.IDs;
using TaskNet.Infrastructure.Persistence.PersistenceDb.Converters;

namespace TaskNet.Infrastructure.Persistence.PersistenceDb.Configurations;

public sealed class TagConfig : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> b)
    {
        b.ToTable("tags");

        b.HasKey(t => t.Id);
        b.Property(t => t.Id)
            .HasConversion(new StronglyTypedIdConverter<TagId>(g => new TagId(g)))
            .ValueGeneratedNever()
            .HasColumnName("id");

        b.Property(t => t.UserId)
            .HasMaxLength(64)
            .IsRequired()
            .HasColumnName("user_id");

        b.Property(t => t.Name)
            .HasMaxLength(64)
            .IsRequired()
            .HasColumnName("name");

        b.Property(t => t.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
        b.Property(t => t.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamptz");

        //b.HasIndex("user_id", "name").IsUnique();
    }
}
