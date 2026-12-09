using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Sleeper.Infrastructure.Web.Endpoints;
using Sleeper.Infrastructure.Web.Middleware.Security;
using Sleeper.Infrastructure.Web.WebSockets;

namespace Sleeper.Infrastructure.Web;

public static class SleeperWebExtensions
{
    public static IServiceCollection AddSleeperWeb(this IServiceCollection services)
    {
        services.AddSingleton<TimerBroadcaster>();
        return services;
    }

    public static WebApplication MapSleeperWeb(this WebApplication app)
    {
        app.UseWebSockets();
        app.UseMiddleware<AccessTokenMiddleware>();
        app.MapTimerEndpoints();
        app.MapTimerSocket("/ws");
        return app;
    }

    public static IEndpointRouteBuilder MapTimerSocket(
        this IEndpointRouteBuilder app,
        PathString path)
    {
        app.MapGet(path, async (
            HttpContext context,
            TimerBroadcaster broadcaster,
            CancellationToken ct) =>
        {
            if (!context.WebSockets.IsWebSocketRequest)
                return Results.BadRequest("Expected a WebSocket connection.");

            using var socket = await context.WebSockets.AcceptWebSocketAsync();
            await broadcaster.HandleAsync(socket, ct);
            return Results.Empty;
        });

        return app;
    }
}