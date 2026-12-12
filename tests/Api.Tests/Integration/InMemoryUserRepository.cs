// Path: tests/Api.Tests/Integration/InMemoryUserRepository.cs
using System.Collections.Concurrent;
using Api.Common.Domain.Entities;
using Api.Common.Domain.Repositories;

namespace Api.Tests.Integration;

/// <summary>
/// In-memory stand-in for the Firestore user repository. It is thread-safe, and
/// <see cref="CreateIfNotExistsAsync"/> is atomic, like the real implementation.
/// </summary>
public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<string, User> _users = new();

    public Task<User?> GetByIdAsync(string id) =>
        Task.FromResult(_users.TryGetValue(id, out var user) ? user : null);

    public Task CreateAsync(User user)
    {
        _users[user.Id] = user;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(User user)
    {
        _users[user.Id] = user;
        return Task.CompletedTask;
    }

    public Task<(User User, bool Created)> CreateIfNotExistsAsync(User user)
    {
        var created = _users.TryAdd(user.Id, user);
        return Task.FromResult((_users[user.Id], created));
    }
}