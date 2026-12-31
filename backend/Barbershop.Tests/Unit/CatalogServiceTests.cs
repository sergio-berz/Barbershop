using Barbershop.Api.Services;

namespace Barbershop.Tests.Unit;

public class CatalogServiceTests
{
    [Fact]
    public void Catalog_returns_the_three_starter_services()
    {
        var catalog = CatalogService.GetCatalog();

        Assert.Equal("Animal Cuts 2000", catalog.ShopName);
        string[] expected = ["Haircut", "Haircut & Beard Trim", "Kids Haircut (Up to 12 y/o)"];
        Assert.Equal(expected, catalog.Services);
    }
}
