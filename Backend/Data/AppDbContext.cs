using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<SampleRecord> SampleRecords => Set<SampleRecord>();
    public DbSet<TripPlan> TripPlans => Set<TripPlan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SampleRecord>(entity =>
        {
            entity.ToTable("SampleRecords");

            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(r => r.Date)
                .HasColumnType("timestamp with time zone");

            entity.Property(r => r.Activation)
                .HasDefaultValue(false);
        });

        modelBuilder.Entity<TripPlan>(entity =>
        {
            entity.ToTable("TripPlans");

            entity.HasKey(t => t.Id);

            entity.Property(t => t.Destination)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(t => t.TravelDate)
                .HasColumnType("date");

            entity.Property(t => t.Travelers)
                .HasDefaultValue(1);

            entity.Property(t => t.Budget)
                .HasColumnType("numeric(12,2)");

            entity.Property(t => t.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Planned");

            entity.Property(t => t.Notes)
                .HasMaxLength(500);

            entity.Property(t => t.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(t => t.Destination);
            entity.HasIndex(t => t.Status);
        });
    }
}