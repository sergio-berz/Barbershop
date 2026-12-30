var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/api/catalog", () => new
{
    shopName = "Animal Cuts 2000",
    services = new[] { "Haircut", "Haircut & Beard Trim", "Kids Haircut (Up to 12 y/o)" }
});

app.Run();
