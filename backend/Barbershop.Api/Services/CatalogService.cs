namespace Barbershop.Api.Services;

public sealed record CatalogResponse(string ShopName, string[] Services);

public static class CatalogService
{
    public static CatalogResponse GetCatalog() => new(
        "Animal Cuts 2000",
        ["Haircut", "Haircut & Beard Trim", "Kids Haircut (Up to 12 y/o)"]);
}
