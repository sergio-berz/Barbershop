using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Barbershop.Api.Services;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Barbershop.Tests.Integration;

public class ShopApiTests
{
    [Fact]
    public async Task Catalog_endpoint_returns_the_public_json_contract()
    {
        await using var app = new WebApplicationFactory<Program>();
        using var client = app.CreateClient(new() { AllowAutoRedirect = false });

        using var response = await client.GetAsync("/api/catalog");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var expected = CatalogService.GetCatalog();
        Assert.Equal(expected.ShopName, json.GetProperty("shopName").GetString());
        Assert.Equal(expected.Services, json.GetProperty("services").Deserialize<string[]>());
    }
}
