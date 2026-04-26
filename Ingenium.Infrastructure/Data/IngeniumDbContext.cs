using Microsoft.EntityFrameworkCore;
using Ingenium.Core.Models;
using Npgsql;

namespace Ingenium.Infrastructure.Data;

public class IngeniumDbContext : DbContext
{
    public IngeniumDbContext(DbContextOptions<IngeniumDbContext> options) : base(options)
    {
    }
    
    
 

    public DbSet<IntelligenceNode> Nodes => Set<IntelligenceNode>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Source> Sources => Set<Source>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Register the pgvector extension for IBM RAG goals
        modelBuilder.HasPostgresExtension("vector");

        // Map Metadata to PostgreSQL JSONB for O(1) attribute access
        modelBuilder.Entity<IntelligenceNode>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(b => b.Metadata)
                .HasColumnType("jsonb");
            entity.Property(e => e.Embedding).HasColumnType("vector(1536)");
            // Defining Many-toMany relationships with Tags

            entity.HasMany(e => e.Tags)
                .WithMany(t => t.Nodes)
                .UsingEntity(j => j.ToTable("NodeTags"));



        });

        modelBuilder.Entity<Source>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne<IntelligenceNode>()
                .WithMany()
                .HasForeignKey(s => s.IntelligenceNodeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);

    }
}