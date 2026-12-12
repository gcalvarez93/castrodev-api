// Path: tests/Api.Tests/Integration/ApiFactory.cs
using Api.Common.Domain.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Api.Tests.Integration;

/// <summary>
/// Starts the real API in the "Testing" environment: no Google credentials are needed,
/// users live in memory and authentication is the header-based <see cref="TestAuthHandler"/>.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    static ApiFactory()
    {
        // Program.cs decides whether to create Firebase and Firestore right after
        // CreateBuilder, so the environment has to be set before the host is built.
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Testing");
    }

    public InMemoryUserRepository Users { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IUserRepository>();
            services.AddSingleton<IUserRepository>(Users);

            services
                .AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
        });
    }
}