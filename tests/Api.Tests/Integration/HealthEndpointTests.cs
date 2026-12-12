// Path: tests/Api.Tests/Integration/HealthEndpointTests.cs
using System.Net;
using FluentAssertions;

namespace Api.Tests.Integration;

public sealed class HealthEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Get_health_returns_ok_without_credentials()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}