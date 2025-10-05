using Microsoft.EntityFrameworkCore;
using Avro.Diagrams.Domain.Entities;
using Avro.Diagrams.Infrastructure.Data.Configurations;

namespace Avro.Diagrams.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets will be added here as entities are created
    public DbSet<Diagram> Diagrams { get; set; } = null!;
    public DbSet<UserSession> UserSessions { get; set; } = null!;
    public DbSet<Comment> Comments { get; set; } = null!;
    public DbSet<Avro.Diagrams.Domain.Entities.Version> Versions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Entity configurations will be applied here
        modelBuilder.ApplyConfiguration(new DiagramConfiguration());
        modelBuilder.ApplyConfiguration(new UserSessionConfiguration());
        modelBuilder.ApplyConfiguration(new CommentConfiguration());
        modelBuilder.ApplyConfiguration(new VersionConfiguration());
    }
}
