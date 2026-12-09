using Microsoft.AspNetCore.Http;
using Sleeper.Application.Interfaces.Connection;
using Sleeper.Infrastructure.Web.Middleware.Security;
using Xunit;

namespace Sleeper.Tests.Infrastructure.Web;

public class AccessTokenMiddlewareTests
{
    private const string ValidToken = "valid-token";

    [Fact]
    public async Task InvokeAsync_ProtectedPathWithoutToken_ReturnsUnauthorizedWithoutCallingNext()
    {
        var connection = new FakeConnectionService(ValidToken);
        var nextCalled = false;
        var middleware = new AccessTokenMiddleware(
            _ => { nextCalled = true; return Task.CompletedTask; },
            connection);
        var context = new DefaultHttpContext();
        context.Request.Path = "/timer/schedule";

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
        Assert.False(nextCalled);
    }

    [Fact]
    public async Task InvokeAsync_ProtectedPathWithValidQueryToken_CallsNext()
    {
        var connection = new FakeConnectionService(ValidToken);
        var nextCalled = false;
        var middleware = new AccessTokenMiddleware(
            _ => { nextCalled = true; return Task.CompletedTask; },
            connection);
        var context = new DefaultHttpContext();
        context.Request.Path = "/ws";
        context.Request.QueryString = new QueryString("?t=valid-token");

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.True(nextCalled);
    }

    [Fact]
    public async Task InvokeAsync_RootWithoutToken_ReturnsUnauthorized()
    {
        var middleware = new AccessTokenMiddleware(
            _ => Task.CompletedTask,
            new FakeConnectionService(ValidToken));
        var context = new DefaultHttpContext();
        context.Request.Path = "/";

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_UnprotectedPathDoesNotRequireToken()
    {
        var nextCalled = false;
        var middleware = new AccessTokenMiddleware(
            _ => { nextCalled = true; return Task.CompletedTask; },
            new FakeConnectionService(ValidToken));
        var context = new DefaultHttpContext();
        context.Request.Path = "/health";

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.True(nextCalled);
    }

    private sealed class FakeConnectionService(string validToken) : IConnectionService
    {
        public bool IsValidToken(string? token) => token == validToken;
        public string? GetConnectionUrl() => null;
    }
}
