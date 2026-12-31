using Barbershop.Api.Contracts;

namespace Barbershop.Api.Services;

public sealed class CatalogService(ICatalogRepository repository)
{
    public async Task<CatalogResponse> GetAsync(CancellationToken cancellationToken)
    {
        var barbers = new List<BarberResponse> { new("any", "Any Available Barber", "First available slot") };
        barbers.AddRange(await repository.GetBarbersAsync(cancellationToken));
        var main = new List<ServiceResponse>();
        var extra = new List<ServiceResponse>();
        foreach (var service in await repository.GetServicesAsync(cancellationToken))
        {
            (service.IsExtra ? extra : main).Add(new ServiceResponse(service.Id, service.Name,
                service.PriceMinCents, service.PriceMaxCents, service.DurationMinutes));
        }
        return new CatalogResponse(barbers, new CatalogServicesResponse(main, extra), ShopSchedule.Week);
    }
}
