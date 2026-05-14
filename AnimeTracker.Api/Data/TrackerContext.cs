using AnimeTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AnimeTracker.Api.Data;

public class TrackerContext : DbContext
{
    public TrackerContext(DbContextOptions<TrackerContext> options)
        : base(options)
    {
    }
    
    public DbSet<MediaEntry> MediaEntries { get; set; }
    public DbSet<MediaStatus> MediaStatuses { get; set; }

    // This method is where you configure the Fluent API
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Always call base first

        // 1. Configure MediaEntry
        modelBuilder.Entity<MediaEntry>(entity =>
        {
            // Set the primary key
            entity.HasKey(e => e.Id);

            // Make Title required and set a maximum length
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);

            // Set a default value for MediaType
            entity.Property(e => e.MediaType)
                .HasDefaultValue("ANIME")
                .HasMaxLength(50);

            // Define the Foreign Key relationship explicitly
            // A MediaEntry has ONE MediaStatus, and a MediaStatus can have MANY MediaEntries
            entity.HasOne(e => e.Status)            // The navigation property in MediaEntry
                .WithMany()                         // We didn't define a List<MediaEntry> in MediaStatus, so we leave this empty
                .HasForeignKey(e => e.StatusId)     // The foreign key property
                .OnDelete(DeleteBehavior.Restrict); // Prevent deleting a status if anime are using it
        });

        // 2. Configure MediaStatus
        modelBuilder.Entity<MediaStatus>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(50);
        });
    }
}
