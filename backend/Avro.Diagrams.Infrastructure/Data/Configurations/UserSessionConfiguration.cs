using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Avro.Diagrams.Domain.Entities;

namespace Avro.Diagrams.Infrastructure.Data.Configurations;

public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.ToTable("user_sessions", "avro_diagrams");

        builder.HasKey(us => us.Id);

        builder.Property(us => us.SessionId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(us => us.CreatedAt)
            .IsRequired();

        builder.Property(us => us.LastActivity)
            .IsRequired();

        builder.Property(us => us.UserAgent)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(us => us.SessionId).IsUnique();
        builder.HasIndex(us => us.LastActivity);
    }
}
