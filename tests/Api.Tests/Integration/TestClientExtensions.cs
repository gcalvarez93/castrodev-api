// Path: tests/Api.Tests/Integration/TestClientExtensions.cs
namespace Api.Tests.Integration;

public static class TestClientExtensions
{
    /// <summary>Makes every request of this client come from the given authenticated user.</summary>
    public static HttpClient AsUser(
        this HttpClient client,
        string userId,
        string? email = null,
        string? name = null)
    {
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserIdHeader, userId);

        if (email is not null)
            client.DefaultRequestHeaders.Add(TestAuthHandler.EmailHeader, email);

        if (name is not null)
            client.DefaultRequestHeaders.Add(TestAuthHandler.NameHeader, name);

        return client;
    }
}