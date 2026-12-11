// Path: src/Common/Application/DTOs/UserIdentity.cs
namespace Api.Common.Application.DTOs;

/// <summary>
/// Identity of the authenticated caller, taken from the validated Firebase token.
/// Used to seed a profile the first time it is needed.
/// </summary>
public sealed record UserIdentity(
    string UserId,
    string Email,
    string Name,
    string PhotoUrl
);