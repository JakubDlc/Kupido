using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Kupido.Tests;

public sealed class HealthTests(WebApplicationFactory<Program> application)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact, Trait("Req", "REQ-NF-04")]
    public async Task Health_ReturnsHealthy()
    {
        using var client = application.CreateClient();
        using var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact, Trait("Req", "REQ-NF-04")]
    public async Task UnknownApiRoute_ReturnsNotFound()
    {
        using var client = application.CreateClient();
        using var response = await client.GetAsync("/api/compose-smoke-missing");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
