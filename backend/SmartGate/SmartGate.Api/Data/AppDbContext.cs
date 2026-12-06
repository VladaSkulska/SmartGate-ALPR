using Microsoft.EntityFrameworkCore;
using SmartGate.Api.Data.Entities;

namespace SmartGate.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<WhitelistPlate> WhitelistPlates => Set<WhitelistPlate>();
    public DbSet<AccessEvent> AccessEvents => Set<AccessEvent>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<WhitelistPlate>(e =>
        {
            e.Property(x => x.PlateNumber).HasMaxLength(16);
            e.HasIndex(x => x.PlateNumber).IsUnique();
            e.Property(x => x.OwnerName).HasMaxLength(128);
        });

        b.Entity<AccessEvent>(e =>
        {
            e.HasIndex(x => x.CapturedAt);
            e.HasIndex(x => x.PlateText);
            e.Property(x => x.RawText).HasMaxLength(32);
            e.Property(x => x.PlateText).HasMaxLength(16);
            e.Property(x => x.DecisionReason).HasMaxLength(32);
            e.Property(x => x.ImagePath).HasMaxLength(256);
        });
    }
}
