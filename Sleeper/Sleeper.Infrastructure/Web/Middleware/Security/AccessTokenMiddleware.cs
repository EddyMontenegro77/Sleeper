using Microsoft.AspNetCore.Http;
using Sleeper.Application.Interfaces.Connection;

namespace Sleeper.Infrastructure.Web.Middleware.Security;

public sealed class AccessTokenMiddleware(RequestDelegate next, IConnectionService connection)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (RequiresToken(context.Request.Path))
        {
            var token = context.Request.Headers["X-Sleeper-Token"].FirstOrDefault()
                        ?? context.Request.Query["t"].FirstOrDefault();

            if (!connection.IsValidToken(token))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }
        }

        await next(context);
    }

    private static bool RequiresToken(PathString path) =>
        path == "/" || path.StartsWithSegments("/timer") || path.StartsWithSegments("/ws");
}