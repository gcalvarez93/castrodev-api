// Path: src/Common/Domain/Repositories/IUserRepository.cs
using Api.Common.Domain.Entities;

namespace Api.Common.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(string id);
    Task CreateAsync(User user);
    Task UpdateAsync(User user);

    /// <summary>
    /// Creates the user only if no profile exists for that id, atomically.
    /// Returns the stored profile and whether this call created it.
    /// </summary>
    Task<(User User, bool Created)> CreateIfNotExistsAsync(User user);
}