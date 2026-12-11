// Path: tests/Api.Tests/Common/GetUserHandlerTests.cs
using Api.Common.Application.DTOs;
using Api.Common.Application.UseCases.GetUser;
using Api.Common.Domain.Entities;
using Api.Common.Domain.Repositories;
using ErrorOr;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Api.Tests.Common;

public sealed class GetUserHandlerTests
{
    private const string UserId = "user-1";

    private readonly Mock<IUserRepository> _users = new();

    private GetUserHandler CreateHandler() => new(_users.Object, NullLogger<GetUserHandler>.Instance);

    private static GetUserQuery CreateQuery(
        string userId = UserId,
        string email = "ana@example.com",
        string name = "Ana Pérez",
        string photoUrl = "https://example.com/ana.png") =>
        new(new UserIdentity(userId, email, name, photoUrl));

    private void SetupCreateIfNotExistsToCreate() =>
        _users
            .Setup(r => r.CreateIfNotExistsAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) => (user, true));

    [Fact]
    public async Task Handle_returns_the_existing_profile_without_creating_one()
    {
        var createdAt = new DateTime(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc);
        _users
            .Setup(r => r.GetByIdAsync(UserId))
            .ReturnsAsync(new User { Id = UserId, Name = "Guardado", Email = "guardado@example.com", CreatedAt = createdAt });

        var result = await CreateHandler().Handle(CreateQuery(), CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Name.Should().Be("Guardado");
        result.Value.Email.Should().Be("guardado@example.com");
        result.Value.CreatedAt.Should().Be(createdAt);
        _users.Verify(r => r.CreateIfNotExistsAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_creates_the_profile_from_the_token_identity_when_it_does_not_exist()
    {
        _users.Setup(r => r.GetByIdAsync(UserId)).ReturnsAsync((User?)null);
        SetupCreateIfNotExistsToCreate();

        var result = await CreateHandler().Handle(CreateQuery(), CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be(UserId);
        result.Value.Name.Should().Be("Ana Pérez");
        result.Value.Email.Should().Be("ana@example.com");
        result.Value.PhotoUrl.Should().Be("https://example.com/ana.png");
        result.Value.Language.Should().Be("es");
        result.Value.Notifications.Should().BeTrue();
        _users.Verify(
            r => r.CreateIfNotExistsAsync(It.Is<User>(u => u.Id == UserId && u.Email == "ana@example.com")),
            Times.Once);
    }

    [Fact]
    public async Task Handle_uses_the_email_prefix_as_name_when_the_token_has_no_name()
    {
        _users.Setup(r => r.GetByIdAsync(UserId)).ReturnsAsync((User?)null);
        SetupCreateIfNotExistsToCreate();

        var result = await CreateHandler().Handle(CreateQuery(name: ""), CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Name.Should().Be("ana");
    }

    [Fact]
    public async Task Handle_creates_an_empty_name_when_the_token_has_neither_name_nor_email()
    {
        _users.Setup(r => r.GetByIdAsync(UserId)).ReturnsAsync((User?)null);
        SetupCreateIfNotExistsToCreate();

        var result = await CreateHandler().Handle(CreateQuery(email: "", name: "", photoUrl: ""), CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Name.Should().BeEmpty();
        result.Value.Email.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_returns_the_stored_profile_when_another_request_creates_it_first()
    {
        var winner = new User { Id = UserId, Name = "Primera petición", Email = "ana@example.com" };
        _users.Setup(r => r.GetByIdAsync(UserId)).ReturnsAsync((User?)null);
        _users
            .Setup(r => r.CreateIfNotExistsAsync(It.IsAny<User>()))
            .ReturnsAsync((winner, false));

        var result = await CreateHandler().Handle(CreateQuery(), CancellationToken.None);

        result.IsError.Should().BeFalse();
        result.Value.Name.Should().Be("Primera petición");
    }

    [Fact]
    public async Task Handle_returns_a_validation_error_when_the_user_id_is_blank()
    {
        var result = await CreateHandler().Handle(CreateQuery(userId: " "), CancellationToken.None);

        result.IsError.Should().BeTrue();
        result.FirstError.Type.Should().Be(ErrorType.Validation);
        _users.Verify(r => r.GetByIdAsync(It.IsAny<string>()), Times.Never);
        _users.Verify(r => r.CreateIfNotExistsAsync(It.IsAny<User>()), Times.Never);
    }
}