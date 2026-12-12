// Path: tests/Api.Tests/Integration/ThrowingUserRepository.cs
using Api.Common.Domain.Entities;
using Api.Common.Domain.Repositories;

namespace Api.Tests.Integration;

/// <summary>Simulates an infrastructure failure (for example Firestore being unavailable).</summary>
public sealed class ThrowingUserRepository : IUserRepository
{
    public const string SecretMessage = "detalle interno secreto";

    public Task<User?> GetByIdAsync(string id) => throw new InvalidOperationException(SecretMessage);

    public Task CreateAsync(User user) => throw new InvalidOperationException(SecretMessage);

    public Task UpdateAsync(User user) => throw new InvalidOperationException(SecretMessage);

    public Task<(User User, bool Created)> CreateIfNotExistsAsync(User user) =>
        throw new InvalidOperationException(SecretMessage);
}