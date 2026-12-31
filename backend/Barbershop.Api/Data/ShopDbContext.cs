using Microsoft.EntityFrameworkCore;

namespace Barbershop.Api.Data;

public sealed class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    public DbSet<Barber> Barbers => Set<Barber>();
    public DbSet<ShopService> Services => Set<ShopService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        var barber = modelBuilder.Entity<Barber>();
        barber.Property(b => b.Id).HasMaxLength(16);
        barber.Property(b => b.Name).HasMaxLength(100);
        barber.Property(b => b.Role).HasMaxLength(100);

        var service = modelBuilder.Entity<ShopService>();
        service.Property(s => s.Id).HasMaxLength(16);
        service.Property(s => s.Name).HasMaxLength(160);
        service.Property(s => s.Category).HasConversion<string>().HasMaxLength(16);
        service.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Services_Category", "\"Category\" IN ('Main', 'Extra')");
            table.HasCheckConstraint("CK_Services_Prices",
                "\"PriceMinCents\" >= 0 AND \"PriceMaxCents\" >= \"PriceMinCents\"");
            table.HasCheckConstraint("CK_Services_Duration", "\"DurationMinutes\" > 0");
        });

        CatalogSeedData.AddTo(modelBuilder);
    }
}
