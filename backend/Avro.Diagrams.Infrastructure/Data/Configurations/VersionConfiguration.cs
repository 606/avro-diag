using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Avro.Diagrams.Domain.Entities;

namespace Avro.Diagrams.Infrastructure.Data.Configurations;

public class VersionConfiguration : IEntityTypeConfiguration<Avro.Diagrams.Domain.Entities.Version>
{
    public void Configure(EntityTypeBuilder<Avro.Diagrams.Domain.Entities.Version> builder)
    {
        builder.ToTable("versions", "avro_diagrams");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.DiagramId)
            .IsRequired();

        builder.Property(v => v.Content)
            .IsRequired();

        builder.Property(v => v.Changes)
            .HasMaxLength(1000);

        builder.Property(v => v.CreatedAt)
            .IsRequired();

        // Relationships
        builder.HasOne(v => v.Diagram)
            .WithMany(d => d.Versions)
            .HasForeignKey(v => v.DiagramId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(v => v.DiagramId);
        builder.HasIndex(v => v.CreatedAt);
    }
}
