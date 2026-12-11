// Path: tests/Api.Tests/Common/UpdateUserHandlerTests.cs
using Api.Common.Application.DTOs;
using Api.Common.Application.UseCases.UpdateUser;
using Api.Common.Domain.Entities;
using Api.Common.Domain.Repositories;
using ErrorOr;
using FluentAssertions;
using Moq;

namespace Api.Tests.Common;

public sealed class UpdateUserHandlerTests
{
    private const string UserId = "user-1";

    private readonly Mock<IUserRepository> _users = new();

    private UpdateUserHandler CreateHandler() => new(_users.Object);

    private static UpdateUserCommand CreateCommand(string userId = UserId, string tokenEmail = "token@example.com") => new(
        new UserIdentity(userId, tokenEmail, "Nombre del token", ""),
        new UpdateUserDto("Nuevo nombre", "https://example.com/foto.png", "en", false, true, false, true, true));

    [Fact]
    public async Task Handle_creates_the_profile_with_the_token_email_when_it_does_not_exist()
    {
        _users.Setup(r => r.GetByIdAsync(UserId)).ReturnsAsync((User?)null);

        var result = await CreateHandler().Handle(CreateCommand(), CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Name.Should().Be("Nuevo nombre");
        result.Value.Email.Should().Be("token@example.com");
        result.Value.Language.Should().Be("en");
        _users.Verify(
            r => r.CreateAsync(It.Is<User>(u => u.Id == UserId && u.Email == "token@example.com")),
            Times.Once);
        _users.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_updates_the_profile_and_keeps_email_and_creation_date()
    {
        var createdAt = new DateTime(2026, 2, 1, 8, 0, 0, DateTimeKind.Utc);
        _users
            .Setup(r => r.GetByIdAsync(UserId))
            .ReturnsAsync(new User { Id = UserId, Email = "guardado@example.com", CreatedAt = createdAt });

        var result = await CreateHandler().Handle(CreateCommand(), CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Name.Should().Be("Nuevo nombre");
        result.Value.Email.Should().Be("guardado@example.com");
        result.Value.CreatedAt.Should().Be(createdAt);
        result.Value.NotificationsBudgets.Should().BeTrue();
        _users.Verify(
            r => r.UpdateAsync(It.Is<User>(u => u.Id == UserId && u.Email == "guardado@example.com" && u.Language == "en")),
            Times.Once);
        _users.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_returns_a_validation_error_when_the_user_id_is_blank()
    {
        var result = await CreateHandler().Handle(CreateCommand(userId: ""), CancellationToken.None);

        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.Validation);
        _users.Verify(r => r.GetByIdAsync(It.IsAny<string>()), Times.Never);
    }
}