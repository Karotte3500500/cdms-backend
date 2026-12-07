using ClothesManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothesManager.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Resident> Residents => Set<Resident>();
    public DbSet<Garment> Garments => Set<Garment>();
    public DbSet<GarmentEvent> GarmentEvents => Set<GarmentEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        var statuses = string.Join(", ", GarmentStatus.All.Select(s => $"'{s}'"));

        modelBuilder.Entity<Resident>(b =>
        {
            b.ToTable("Residents", t =>
                t.HasCheckConstraint("CK_Residents_Name", "length(trim(name)) > 0"));
            b.HasKey(r => r.Id);
            b.Property(r => r.Id).HasColumnName("id").ValueGeneratedOnAdd();
            b.Property(r => r.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            b.Property(r => r.Note).HasColumnName("note");
        });

        modelBuilder.Entity<Garment>(b =>
        {
            b.ToTable("Garments", t =>
            {
                t.HasCheckConstraint("CK_Garments_Name", "length(trim(name)) > 0");
                t.HasCheckConstraint("CK_Garments_Category", "length(trim(category)) > 0");
                t.HasCheckConstraint("CK_Garments_Status", $"status IN ({statuses})");
            });
            b.HasKey(g => g.Id);
            b.Property(g => g.Id).HasColumnName("id").ValueGeneratedOnAdd();
            b.Property(g => g.ResidentId).HasColumnName("resident_id");
            b.Property(g => g.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            b.Property(g => g.Category).HasColumnName("category").HasMaxLength(50).IsRequired();
            b.Property(g => g.Note).HasColumnName("note");
            b.Property(g => g.PhotoFilename).HasColumnName("photo_filename");
            b.Property(g => g.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            b.Property(g => g.CreatedAtUtc).HasColumnName("created_at").IsRequired();
            b.HasOne(g => g.Resident)
                .WithMany(r => r.Garments)
                .HasForeignKey(g => g.ResidentId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(g => g.ResidentId).HasDatabaseName("IX_Garments_resident_id");
        });

        modelBuilder.Entity<GarmentEvent>(b =>
        {
            b.ToTable("GarmentEvents", t =>
            {
                t.HasCheckConstraint("CK_GarmentEvents_FromStatus",
                    $"from_status IS NULL OR from_status IN ({statuses})");
                t.HasCheckConstraint("CK_GarmentEvents_ToStatus", $"to_status IN ({statuses})");
            });
            b.HasKey(e => e.Id);
            b.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            b.Property(e => e.GarmentId).HasColumnName("garment_id");
            b.Property(e => e.FromStatus).HasColumnName("from_status").HasMaxLength(20);
            b.Property(e => e.ToStatus).HasColumnName("to_status").HasMaxLength(20).IsRequired();
            b.Property(e => e.ChangedAtUtc).HasColumnName("changed_at").IsRequired();
            b.HasOne(e => e.Garment)
                .WithMany(g => g.Events)
                .HasForeignKey(e => e.GarmentId)
                .OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(e => new { e.GarmentId, e.ChangedAtUtc })
                .HasDatabaseName("IX_GarmentEvents_garment_id_changed_at");
        });
    }
}
