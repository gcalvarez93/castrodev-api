// Path: src/Common/Application/UseCases/GetUser/GetUserQuery.cs
using Api.Common.Application.DTOs;
using ErrorOr;
using MediatR;

namespace Api.Common.Application.UseCases.GetUser;

public sealed record GetUserQuery(UserIdentity Identity) : IRequest<ErrorOr<UserResponseDto>>;