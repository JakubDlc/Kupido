using Kupido.Api.Data;
using Kupido.Api.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kupido.Tests;

public sealed class ListingsApiFactory : WebApplicationFactory<Program>
{
    private readonly string databaseName = $"kupido-tests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var registrations = services
                .Where(descriptor =>
                    descriptor.ServiceType == typeof(KupidoDbContext)
                    || descriptor.ServiceType == typeof(DbContextOptions)
                    || descriptor.ServiceType == typeof(DbContextOptions<KupidoDbContext>)
                    || (descriptor.ServiceType.IsGenericType
                        && descriptor.ServiceType.GetGenericArguments().Contains(typeof(KupidoDbContext))))
                .ToList();

            foreach (var registration in registrations)
            {
                services.Remove(registration);
            }

            services.AddDbContext<KupidoDbContext>(options => options.UseInMemoryDatabase(databaseName));
        });
    }

    public async Task<IReadOnlyList<Listing>> GetListingsAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<KupidoDbContext>();

        return await context.Listings.AsNoTracking().ToListAsync();
    }
}
