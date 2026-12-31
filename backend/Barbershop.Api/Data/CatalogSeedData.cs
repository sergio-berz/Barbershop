using Microsoft.EntityFrameworkCore;

namespace Barbershop.Api.Data;

internal static class CatalogSeedData
{
    public static void AddTo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Barber>().HasData(
            new Barber { Id = "b1", Name = "Alex", Role = "Master Barber" },
            new Barber { Id = "b2", Name = "Nick", Role = "Senior Stylist" },
            new Barber { Id = "b3", Name = "John", Role = "Beard Specialist" });

        modelBuilder.Entity<ShopService>().HasData(
            Service("m1", "Haircut", ServiceCategory.Main, 1400, 30),
            Service("m2", "Haircut & Beard Trim", ServiceCategory.Main, 1600, 45),
            Service("m3", "Haircut & Beard Care", ServiceCategory.Main, 1600, 45),
            Service("m4", "Haircut & Beard Care (Straight Razor)", ServiceCategory.Main, 2000, 50),
            Service("m5", "Beard Trim (Single Guard)", ServiceCategory.Main, 400, 15),
            Service("m6", "Beard Care", ServiceCategory.Main, 700, 20),
            Service("m7", "Beard Care (Straight Razor)", ServiceCategory.Main, 1000, 30),
            Service("m8", "Traditional Straight Razor Shave", ServiceCategory.Main, 1400, 35),
            Service("m9", "Kids Haircut (Up to 12 y/o)", ServiceCategory.Main, 1200, 30),
            Service("e1", "Grey Hair Coverage - Hair", ServiceCategory.Extra, 500, 20, priceMaxCents: 1000),
            Service("e2", "Grey Hair Coverage - Beard", ServiceCategory.Extra, 700, 15),
            Service("e3", "Threading Hair Removal", ServiceCategory.Extra, 200, 10, priceMaxCents: 500),
            Service("e4", "Scalp Revitalizing Treatment", ServiceCategory.Extra, 700, 15),
            Service("e5", "Extra Wash", ServiceCategory.Extra, 200, 5));
    }

    private static ShopService Service(
        string id,
        string name,
        ServiceCategory category,
        int priceMinCents,
        int durationMinutes,
        int? priceMaxCents = null) => new()
    {
        Id = id,
        Name = name,
        Category = category,
        PriceMinCents = priceMinCents,
        PriceMaxCents = priceMaxCents ?? priceMinCents,
        DurationMinutes = durationMinutes
    };
}
