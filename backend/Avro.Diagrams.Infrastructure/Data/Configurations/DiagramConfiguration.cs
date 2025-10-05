using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Avro.Diagrams.Domain.Entities;

namespace Avro.Diagrams.Infrastructure.Data.Configurations;

public class DiagramConfiguration : IEntityTypeConfiguration<Diagram>
{
    public void Configure(EntityTypeBuilder<Diagram> builder)
    {
        builder.ToTable("diagrams", "avro_diagrams");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(d => d.Content)
            .IsRequired();

        builder.Property(d => d.DiagramType)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.CreatedAt)
            .IsRequired();

        builder.Property(d => d.UpdatedAt)
            .IsRequired();

        // Relationships
        builder.HasMany(d => d.Versions)
            .WithOne(v => v.Diagram)
            .HasForeignKey(v => v.DiagramId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.Comments)
            .WithOne(c => c.Diagram)
            .HasForeignKey(c => c.DiagramId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(d => d.CreatedAt);
        builder.HasIndex(d => d.UpdatedAt);
        builder.HasIndex(d => d.DiagramType);
    }
}
