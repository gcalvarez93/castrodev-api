// Path: src/Common/Application/Mappings/UserMappings.cs
using Api.Common.Application.DTOs;
using Api.Common.Domain.Entities;

namespace Api.Common.Application.Mappings;

public static class UserMappings
{
    public static UserResponseDto ToResponseDto(this User user) => new(
        user.Id,
        user.Name,
        user.Email,
        user.PhotoUrl,
        user.Language,
        user.Notifications,
        user.NotificationsGeneral,
        user.NotificationsTransactions,
        user.NotificationsBudgets,
        user.NotificationsReports,
        user.CreatedAt
    );
}