using Barbershop.Api.Contracts;

namespace Barbershop.Api.Services;

public interface ICatalogRepository
{
    Task<IReadOnlyList<BarberResponse>> GetBarbersAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<CatalogServiceEntry>> GetServicesAsync(CancellationToken cancellationToken);
}

public sealed record CatalogServiceEntry(
    string Id,
    string Name,
    bool IsExtra,
    int PriceMinCents,
    int PriceMaxCents,
    int DurationMinutes);
