// Path: src/Common/Presentation/UserEndpoints.cs
using System.Security.Claims;
using Api.Common.Application.DTOs;
using Api.Common.Application.UseCases.GetUser;
using Api.Common.Application.UseCases.UpdateUser;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Common.Presentation;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/common/users")
            .RequireAuthorization();

        group.MapGet("/me", async (
            HttpContext context,
            ISender sender) =>
        {
            var identity = GetIdentity(context.User);
            if (identity is null) return Results.Unauthorized();

            var result = await sender.Send(new GetUserQuery(identity));
            return result.Match(Results.Ok, ToProblem);
        });

        group.MapPut("/me", async (
            [FromBody] UpdateUserDto dto,
            HttpContext context,
            ISender sender) =>
        {
            var identity = GetIdentity(context.User);
            if (identity is null) return Results.Unauthorized();

            var result = await sender.Send(new UpdateUserCommand(identity, dto));
            return result.Match(Results.Ok, ToProblem);
        });
    }

    // Identity comes from the validated Firebase token. Claim names are checked in both their
    // raw form and the form the JWT handler maps them to, so it works with either setting.
    private static UserIdentity? GetIdentity(ClaimsPrincipal principal)
    {
        var userId = principal.FindFirst("user_id")?.Value;
        if (string.IsNullOrWhiteSpace(userId)) return null;

        return new UserIdentity(
            userId,
            FirstClaim(principal, "email", ClaimTypes.Email),
            FirstClaim(principal, "name", ClaimTypes.Name),
            FirstClaim(principal, "picture"));
    }

    private static string FirstClaim(ClaimsPrincipal principal, params string[] types)
    {
        foreach (var type in types)
        {
            var value = principal.FindFirst(type)?.Value;
            if (!string.IsNullOrWhiteSpace(value)) return value;
        }

        return string.Empty;
    }

    private static IResult ToProblem(List<Error> errors)
    {
        var error = errors[0];

        return error.Type switch
        {
            ErrorType.Validation => Results.Problem(error.Description, statusCode: StatusCodes.Status400BadRequest),
            ErrorType.NotFound => Results.Problem(error.Description, statusCode: StatusCodes.Status404NotFound),
            _ => Results.Problem(error.Description, statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}