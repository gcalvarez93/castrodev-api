// Path: src/Common/Application/UseCases/UpdateUser/UpdateUserHandler.cs
using Api.Common.Application.DTOs;
using Api.Common.Application.Mappings;
using Api.Common.Domain.Entities;
using Api.Common.Domain.Repositories;
using ErrorOr;
using MediatR;

namespace Api.Common.Application.UseCases.UpdateUser;

public sealed class UpdateUserHandler(
    IUserRepository repository
) : IRequestHandler<UpdateUserCommand, ErrorOr<UserResponseDto>>
{
    public async Task<ErrorOr<UserResponseDto>> Handle(
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        var identity = request.Identity;

        if (string.IsNullOrWhiteSpace(identity.UserId))
            return Error.Validation("User.InvalidId", "User id cannot be empty.");

        var existing = await repository.GetByIdAsync(identity.UserId);

        var user = new User
        {
            Id = identity.UserId,
            Name = request.Dto.Name,
            // The email comes from the verified token, never from the client payload.
            Email = existing?.Email ?? identity.Email,
            PhotoUrl = request.Dto.PhotoUrl,
            Language = request.Dto.Language,
            Notifications = request.Dto.Notifications,
            NotificationsGeneral = request.Dto.NotificationsGeneral,
            NotificationsTransactions = request.Dto.NotificationsTransactions,
            NotificationsBudgets = request.Dto.NotificationsBudgets,
            NotificationsReports = request.Dto.NotificationsReports,
            CreatedAt = existing?.CreatedAt ?? DateTime.UtcNow
        };

        if (existing is null)
            await repository.CreateAsync(user);
        else
            await repository.UpdateAsync(user);

        return user.ToResponseDto();
    }
}