// Path: src/Common/Application/UseCases/GetUser/GetUserHandler.cs
using Api.Common.Application.DTOs;
using Api.Common.Application.Mappings;
using Api.Common.Domain.Entities;
using Api.Common.Domain.Repositories;
using ErrorOr;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Api.Common.Application.UseCases.GetUser;

public sealed class GetUserHandler(
    IUserRepository repository,
    ILogger<GetUserHandler> logger
) : IRequestHandler<GetUserQuery, ErrorOr<UserResponseDto>>
{
    public async Task<ErrorOr<UserResponseDto>> Handle(
        GetUserQuery request,
        CancellationToken cancellationToken)
    {
        var identity = request.Identity;

        if (string.IsNullOrWhiteSpace(identity.UserId))
            return Error.Validation("User.InvalidId", "User id cannot be empty.");

        var user = await repository.GetByIdAsync(identity.UserId);
        if (user is not null) return user.ToResponseDto();

        // First access: the account exists in Firebase Auth but has no profile yet.
        // Creation is atomic, so concurrent first requests end up with a single profile.
        var (stored, created) = await repository.CreateIfNotExistsAsync(NewUser(identity));

        if (created)
            logger.LogInformation("Created profile for user {UserId}", stored.Id);

        return stored.ToResponseDto();
    }

    private static User NewUser(UserIdentity identity) => new()
    {
        Id = identity.UserId,
        Email = identity.Email,
        Name = ResolveName(identity),
        PhotoUrl = identity.PhotoUrl,
        CreatedAt = DateTime.UtcNow
    };

    private static string ResolveName(UserIdentity identity)
    {
        if (!string.IsNullOrWhiteSpace(identity.Name)) return identity.Name.Trim();

        var at = identity.Email.IndexOf('@');
        return at > 0 ? identity.Email[..at] : string.Empty;
    }
}