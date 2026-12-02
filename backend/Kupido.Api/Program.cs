using Kupido.Api.Data;
using Kupido.Api.Repositories;
using Kupido.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();

var configuredConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var connectionString = configuredConnectionString
    ?? "Host=localhost;Database=kupido;Username=kupido;Password=kupido-local-only";

builder.Services.AddDbContext<KupidoDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IListingRepository, ListingRepository>();
builder.Services.AddScoped<IListingService, ListingService>();

var app = builder.Build();

// Apply migrations only when a database connection is configured (docker compose).
// Test hosts without a configured connection string keep their own provider.
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();

    if (configuredConnectionString is not null && context.Database.IsRelational())
    {
        await context.Database.MigrateAsync();
    }
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapHealthChecks("/api/health");
app.MapControllers();
app.Run();

public partial class Program { }
