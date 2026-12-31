using Barbershop.Api.Contracts;
using Barbershop.Api.Services;

namespace Barbershop.Tests.Unit;

public class CatalogServiceTests
{
    private readonly CatalogService service = new(new FakeCatalogRepository());

    [Fact]
    public async Task Any_available_barber_precedes_the_staff()
    {
        var catalog = await service.GetAsync(CancellationToken.None);
        Assert.Equal(new[] { "any", "b1", "b2", "b3" }, catalog.Barbers.Select(b => b.Id));
        Assert.Equal("Any Available Barber", catalog.Barbers[0].Name);
    }

    [Fact]
    public async Task Main_services_and_extras_are_separated()
    {
        var catalog = await service.GetAsync(CancellationToken.None);
        Assert.Equal("Haircut", Assert.Single(catalog.Services.Main).Name);
        Assert.Equal("Grey Hair Coverage - Hair", Assert.Single(catalog.Services.Extra).Name);
    }

    [Fact]
    public async Task Prices_and_durations_are_preserved()
    {
        var catalog = await service.GetAsync(CancellationToken.None);
        Assert.Equal(new ServiceResponse("m1", "Haircut", 1400, 1400, 30),
            Assert.Single(catalog.Services.Main));
        Assert.Equal(new ServiceResponse("e1", "Grey Hair Coverage - Hair", 500, 1000, 20),
            Assert.Single(catalog.Services.Extra));
    }

    [Theory]
    [InlineData(0, "Monday", null, null)]
    [InlineData(1, "Tuesday", "09:00", "20:00")]
    [InlineData(2, "Wednesday", "09:00", "20:00")]
    [InlineData(3, "Thursday", "09:00", "20:00")]
    [InlineData(4, "Friday", "09:00", "20:00")]
    [InlineData(5, "Saturday", "09:00", "18:00")]
    [InlineData(6, "Sunday", null, null)]
    public void Weekly_schedule_uses_Athens_hours(int index, string day, string? opens, string? closes)
    {
        Assert.Equal(7, ShopSchedule.Week.Count);
        Assert.Equal(new OpeningDay(day, opens, closes), ShopSchedule.Week[index]);
    }

    private sealed class FakeCatalogRepository : ICatalogRepository
    {
        public Task<IReadOnlyList<BarberResponse>> GetBarbersAsync(CancellationToken token) =>
            Task.FromResult<IReadOnlyList<BarberResponse>>([
                new("b1", "Alex", "Master Barber"),
                new("b2", "Nick", "Senior Stylist"),
                new("b3", "John", "Beard Specialist")
            ]);

        public Task<IReadOnlyList<CatalogServiceEntry>> GetServicesAsync(CancellationToken token) =>
            Task.FromResult<IReadOnlyList<CatalogServiceEntry>>([
                new("e1", "Grey Hair Coverage - Hair", true, 500, 1000, 20),
                new("m1", "Haircut", false, 1400, 1400, 30)
            ]);
    }
}
