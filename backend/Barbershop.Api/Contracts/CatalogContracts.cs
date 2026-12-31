namespace Barbershop.Api.Contracts;

public sealed record BarberResponse(string Id, string Name, string Role);
public sealed record ServiceResponse(string Id, string Name, int PriceMinCents, int PriceMaxCents, int DurationMinutes);
public sealed record CatalogServicesResponse(IReadOnlyList<ServiceResponse> Main, IReadOnlyList<ServiceResponse> Extra);
public sealed record OpeningDay(string Day, string? OpensAt, string? ClosesAt);
public sealed record CatalogResponse(IReadOnlyList<BarberResponse> Barbers, CatalogServicesResponse Services,
    IReadOnlyList<OpeningDay> OpeningHours);
