using Barbershop.Api.Contracts;
using Barbershop.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Barbershop.Api.Data;

public sealed class CatalogRepository(ShopDbContext db) : ICatalogRepository
{
    public async Task<IReadOnlyList<BarberResponse>> GetBarbersAsync(CancellationToken cancellationToken) =>
        await db.Barbers.AsNoTracking()
            .OrderBy(barber => barber.Id)
            .Select(barber => new BarberResponse(barber.Id, barber.Name, barber.Role))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CatalogServiceEntry>> GetServicesAsync(CancellationToken cancellationToken) =>
        await db.Services.AsNoTracking()
            .OrderBy(service => service.Id)
            .Select(service => new CatalogServiceEntry(
                service.Id,
                service.Name,
                service.Category == ServiceCategory.Extra,
                service.PriceMinCents,
                service.PriceMaxCents,
                service.DurationMinutes))
            .ToListAsync(cancellationToken);
}
