// Path: tests/Api.Tests/Common/GlobalExceptionHandlerTests.cs
using Api.Common.Presentation;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Api.Tests.Common;

public sealed class GlobalExceptionHandlerTests
{
    private static GlobalExceptionHandler CreateHandler() => new(NullLogger<GlobalExceptionHandler>.Instance);

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Path = "/api/common/users/me";
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<string> ReadBodyAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return await new StreamReader(context.Response.Body).ReadToEndAsync();
    }

    [Fact]
    public async Task TryHandle_returns_a_500_problem_without_leaking_the_exception_message()
    {
        var context = CreateContext();

        var handled = await CreateHandler().TryHandleAsync(
            context, new InvalidOperationException("detalle interno secreto"), CancellationToken.None);

        var body = await ReadBodyAsync(context);
        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        context.Response.ContentType.Should().StartWith("application/problem+json");
        body.Should().Contain("An unexpected error occurred.");
        body.Should().Contain("traceId");
        body.Should().NotContain("detalle interno secreto");
    }

    [Fact]
    public async Task TryHandle_maps_a_bad_http_request_to_its_own_status_code()
    {
        var context = CreateContext();

        var handled = await CreateHandler().TryHandleAsync(
            context, new BadHttpRequestException("cuerpo mal formado", StatusCodes.Status400BadRequest), CancellationToken.None);

        var body = await ReadBodyAsync(context);
        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        body.Should().Contain("The request is not valid.");
        body.Should().NotContain("cuerpo mal formado");
    }

    [Fact]
    public async Task TryHandle_does_not_write_a_body_when_the_client_cancelled_the_request()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var context = CreateContext();
        context.RequestAborted = cancellation.Token;

        var handled = await CreateHandler().TryHandleAsync(
            context, new OperationCanceledException(), CancellationToken.None);

        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(499);
        (await ReadBodyAsync(context)).Should().BeEmpty();
    }
}