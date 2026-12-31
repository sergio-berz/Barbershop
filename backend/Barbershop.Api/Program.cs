using Barbershop.Api.Data;
using Barbershop.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<ShopDbContext>((services, options) =>
{
    var connection = services.GetRequiredService<IConfiguration>().GetConnectionString("Barbershop");
    if (string.IsNullOrWhiteSpace(connection))
        throw new InvalidOperationException("Run bash shop setup and start the API with bash shop api.");
    options.UseNpgsql(connection);
});
builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<CatalogService>();

var app = builder.Build();
app.UseExceptionHandler();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/health/db", async (ShopDbContext db, CancellationToken token) =>
    await db.Database.CanConnectAsync(token)
        ? Results.Ok(new { status = "ok" })
        : Results.Problem("Could not connect to PostgreSQL.", statusCode: 503));
app.MapControllers();
app.Run();

// WebApplicationFactory starts this application in integration tests.
public partial class Program { }
