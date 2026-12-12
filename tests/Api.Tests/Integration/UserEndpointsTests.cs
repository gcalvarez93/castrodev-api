// Path: tests/Api.Tests/Integration/UserEndpointsTests.cs
using System.Net;
using System.Net.Http.Json;
using Api.Common.Application.DTOs;
using Api.Common.Domain.Repositories;
using FluentAssertions;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Api.Tests.Integration;

public sealed class UserEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string MeUrl = "/api/common/users/me";

    // Each test uses its own user, so tests do not depend on each other through shared state.
    private static string NewUserId() => $"user-{Guid.NewGuid():N}";

    [Fact]
    public async Task Get_me_without_credentials_returns_401()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync(MeUrl);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Get_me_creates_the_profile_from_the_token_on_first_access()
    {
        var userId = NewUserId();
        using var client = factory.CreateClient().AsUser(userId, "ana@example.com", "Ana Perez");

        var response = await client.GetAsync(MeUrl);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var profile = await response.Content.ReadFromJsonAsync<UserResponseDto>();
        profile.Should().NotBeNull();
        profile!.Id.Should().Be(userId);
        profile.Name.Should().Be("Ana Perez");
        profile.Email.Should().Be("ana@example.com");
        (await factory.Users.GetByIdAsync(userId)).Should().NotBeNull();
    }

    [Fact]
    public async Task Get_me_returns_the_same_profile_on_repeated_requests()
    {
        using var client = factory.CreateClient().AsUser(NewUserId(), "ana@example.com", "Ana Perez");

        var first = await (await client.GetAsync(MeUrl)).Content.ReadFromJsonAsync<UserResponseDto>();
        var second = await (await client.GetAsync(MeUrl)).Content.ReadFromJsonAsync<UserResponseDto>();

        second.Should().Be(first);
    }

    [Fact]
    public async Task Get_me_creates_a_single_profile_when_requests_arrive_at_the_same_time()
    {
        using var client = factory.CreateClient().AsUser(NewUserId(), "ana@example.com", "Ana Perez");

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 10).Select(_ => client.GetAsync(MeUrl)));

        responses.Should().OnlyContain(r => r.StatusCode == HttpStatusCode.OK);
        var profiles = await Task.WhenAll(
            responses.Select(r => r.Content.ReadFromJsonAsync<UserResponseDto>()));
        profiles.Select(p => p!.CreatedAt).Distinct().Should().HaveCount(1);
    }

    [Fact]
    public async Task Put_me_before_any_get_stores_the_profile_with_the_token_email()
    {
        using var client = factory.CreateClient().AsUser(NewUserId(), "ana@example.com", "Ana Perez");
        var update = new UpdateUserDto("Nuevo Nombre", "", "en", false, true, false, true, true);

        var put = await client.PutAsJsonAsync(MeUrl, update);

        put.StatusCode.Should().Be(HttpStatusCode.OK);
        var saved = await put.Content.ReadFromJsonAsync<UserResponseDto>();
        saved!.Name.Should().Be("Nuevo Nombre");
        saved.Email.Should().Be("ana@example.com");

        var get = await client.GetFromJsonAsync<UserResponseDto>(MeUrl);
        get!.Name.Should().Be("Nuevo Nombre");
        get.Language.Should().Be("en");
        get.Email.Should().Be("ana@example.com");
    }

    [Fact]
    public async Task Get_me_returns_a_problem_response_without_leaking_details_when_the_repository_fails()
    {
        using var failing = factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IUserRepository>();
                services.AddSingleton<IUserRepository, ThrowingUserRepository>();
            }));
        using var client = failing.CreateClient().AsUser(NewUserId(), "ana@example.com", "Ana Perez");

        var response = await client.GetAsync(MeUrl);

        var body = await response.Content.ReadAsStringAsync();
        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        body.Should().Contain("traceId");
        body.Should().NotContain(ThrowingUserRepository.SecretMessage);
    }
}