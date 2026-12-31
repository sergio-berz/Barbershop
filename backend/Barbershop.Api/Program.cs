using Barbershop.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/catalog", () => CatalogService.GetCatalog());

app.Run();

// WebApplicationFactory uses this entry point in the integration test.
public partial class Program { }
