namespace Barbershop.Api.Data;

public enum ServiceCategory
{
    Main,
    Extra
}

public sealed class ShopService
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public ServiceCategory Category { get; set; }
    public int PriceMinCents { get; set; }
    public int PriceMaxCents { get; set; }
    public int DurationMinutes { get; set; }
}
