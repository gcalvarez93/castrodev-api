// Path: src/Common/Application/UseCases/UpdateUser/UpdateUserCommand.cs
using Api.Common.Application.DTOs;
using ErrorOr;
using MediatR;

namespace Api.Common.Application.UseCases.UpdateUser;

public sealed record UpdateUserCommand(
    UserIdentity Identity,
    UpdateUserDto Dto
) : IRequest<ErrorOr<UserResponseDto>>;