using Microsoft.EntityFrameworkCore;
using SpecimenCheckinApi.Domain.Entities;

namespace SpecimenCheckinApi.Infrastructure.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Lab> Labs => Set<Lab>();
    public DbSet<Manifest> Manifests => Set<Manifest>();
    public DbSet<Specimen> Specimens => Set<Specimen>();
    public DbSet<Discrepancy> Discrepancies => Set<Discrepancy>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasOne(m => m.Lab)
            .WithMany(l => l.Users)
            .HasForeignKey(m => m.LabId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Username)
            .IsUnique();
        
        modelBuilder.Entity<Lab>()
            .HasIndex(l => l.Name)
            .IsUnique();

        modelBuilder.Entity<Manifest>()
            .HasOne(m => m.Lab)
            .WithMany(l => l.Manifests)
            .HasForeignKey(m => m.LabId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Manifest>()
            .HasIndex(m => new { m.LabId, m.Code })
            .IsUnique();

        modelBuilder.Entity<Specimen>()
            .HasOne(s => s.Manifest)
            .WithMany(m => m.Specimens)
            .HasForeignKey(s => s.ManifestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Specimen>()
            .HasIndex(s => new { s.ManifestId, s.Code })
            .IsUnique();

        modelBuilder.Entity<Discrepancy>()
            .HasOne(d => d.Manifest)
            .WithMany(m => m.Discrepancies)
            .HasForeignKey(d => d.ManifestId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Discrepancy>()
            .HasOne(d => d.Specimen)
            .WithMany(s => s.Discrepancies)
            .HasForeignKey(d => d.SpecimenId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Manifest>()
            .Property(m => m.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Specimen>()
            .Property(s => s.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Discrepancy>()
            .Property(d => d.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Discrepancy>()
            .Property(d => d.Type)
            .HasConversion<string>();
    }
}
