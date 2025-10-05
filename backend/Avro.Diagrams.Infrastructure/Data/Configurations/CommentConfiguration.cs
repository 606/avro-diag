using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Avro.Diagrams.Domain.Entities;

namespace Avro.Diagrams.Infrastructure.Data.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("comments", "avro_diagrams");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.DiagramId)
            .IsRequired();

        builder.Property(c => c.Author)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Content)
            .IsRequired();

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        // Relationships
        builder.HasOne(c => c.Diagram)
            .WithMany(d => d.Comments)
            .HasForeignKey(c => c.DiagramId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes
        builder.HasIndex(c => c.DiagramId);
        builder.HasIndex(c => c.CreatedAt);
    }
}
