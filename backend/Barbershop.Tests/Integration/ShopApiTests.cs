using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Barbershop.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Barbershop.Tests.Integration;

// Each test owns a container, so stopping the database cannot affect other tests.
public class ShopApiTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer database = new PostgreSqlBuilder("postgres:17")
        .WithDatabase("barbershop_test")
        .WithUsername("barbershop_test")
        .WithPassword(Guid.NewGuid().ToString("N"))
        .Build();

    private WebApplicationFactory<Program> factory = null!;
    private HttpClient client = null!;

    public async Task InitializeAsync()
    {
        await database.StartAsync();
        factory = new TestApiFactory(database.GetConnectionString());
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
        Assert.Equal("barbershop_test", db.Database.GetDbConnection().Database);
        await db.Database.MigrateAsync();
        client = factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        try
        {
            client?.Dispose();
            if (factory is not null) await factory.DisposeAsync();
        }
        finally
        {
            await database.DisposeAsync();
        }
    }

    [Fact]
    public async Task Migration_seeds_three_physical_barbers_and_fourteen_services()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
        var barbers = await db.Barbers.OrderBy(b => b.Id).ToListAsync();
        Assert.Equal(new[] { "b1", "b2", "b3" }, barbers.Select(b => b.Id));
        Assert.Equal(new[] { "Alex", "Nick", "John" }, barbers.Select(b => b.Name));
        Assert.Equal(14, await db.Services.CountAsync());
        Assert.Equal(9, await db.Services.CountAsync(s => s.Category == ServiceCategory.Main));
        Assert.Equal(5, await db.Services.CountAsync(s => s.Category == ServiceCategory.Extra));
    }

    [Fact]
    public async Task Catalog_returns_the_public_contract_and_seeded_prices()
    {
        using var response = await client.GetAsync("/api/catalog");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var catalog = await response.Content.ReadFromJsonAsync<JsonElement>();
        var barbers = catalog.GetProperty("barbers");
        Assert.Equal(4, barbers.GetArrayLength());
        Assert.Equal("any", barbers[0].GetProperty("id").GetString());
        Assert.Equal(7, catalog.GetProperty("openingHours").GetArrayLength());
        var main = catalog.GetProperty("services").GetProperty("main");
        var extras = catalog.GetProperty("services").GetProperty("extra");
        Assert.Equal(9, main.GetArrayLength());
        Assert.Equal(5, extras.GetArrayLength());
        var haircut = main.EnumerateArray().Single(s => s.GetProperty("id").GetString() == "m1");
        Assert.Equal("Haircut", haircut.GetProperty("name").GetString());
        Assert.Equal(1400, haircut.GetProperty("priceMinCents").GetInt32());
        Assert.Equal(1400, haircut.GetProperty("priceMaxCents").GetInt32());
        Assert.Equal(30, haircut.GetProperty("durationMinutes").GetInt32());
        var coverage = extras.EnumerateArray().Single(s => s.GetProperty("id").GetString() == "e1");
        Assert.Equal("Grey Hair Coverage - Hair", coverage.GetProperty("name").GetString());
        Assert.Equal(500, coverage.GetProperty("priceMinCents").GetInt32());
        Assert.Equal(1000, coverage.GetProperty("priceMaxCents").GetInt32());
        Assert.Equal(20, coverage.GetProperty("durationMinutes").GetInt32());
    }

    [Fact]
    public async Task Next_request_reflects_a_barber_name_change()
    {
        async Task<string?> ReadName()
        {
            var json = await client.GetFromJsonAsync<JsonElement>("/api/catalog");
            return json.GetProperty("barbers").EnumerateArray()
                .Single(b => b.GetProperty("id").GetString() == "b1").GetProperty("name").GetString();
        }

        Assert.Equal("Alex", await ReadName());
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
            var barber = await db.Barbers.SingleAsync(b => b.Id == "b1");
            barber.Name = "Alexander";
            await db.SaveChangesAsync();
            await db.Database.MigrateAsync();
        }
        Assert.Equal("Alexander", await ReadName());
    }

    [Fact]
    public async Task Api_stays_alive_when_database_stops()
    {
        using var healthy = await client.GetAsync("/health/db");
        Assert.Equal(HttpStatusCode.OK, healthy.StatusCode);
        await database.StopAsync();
        using var api = await client.GetAsync("/health");
        using var db = await client.GetAsync("/health/db");
        using var catalog = await client.GetAsync("/api/catalog");
        Assert.Equal(HttpStatusCode.OK, api.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, db.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, catalog.StatusCode);
    }

    private sealed class TestApiFactory(string connectionString) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:Barbershop", connectionString);
        }
    }
}
